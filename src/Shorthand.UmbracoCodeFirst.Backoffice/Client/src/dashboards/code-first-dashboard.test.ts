import { beforeEach, describe, expect, it, vi } from "vitest";
import type { StatusItem, StatusResponse } from "../types/code-first.types";

vi.mock("@umbraco-cms/backoffice/lit-element", () => ({
  UmbLitElement: class {
    localize = {
      term: (key: string, ...args: unknown[]) => (args.length > 0 ? `${key}(${args.join("|")})` : key),
      lang: () => "en",
    };
    connectedCallback(): void {}
  },
}));

vi.mock("@umbraco-cms/backoffice/external/lit", () => {
  const template = (parts: TemplateStringsArray, ...values: unknown[]) =>
    parts.reduce(
      (result, part, index) =>
        result + part + (Array.isArray(values[index])
          ? values[index].join("")
          : String(values[index] ?? "")),
      "",
    );
  return {
    html: template,
    css: template,
    customElement: () => (target: unknown) => target,
    state: () => () => {},
  };
});

vi.mock("@umbraco-cms/backoffice/workspace", () => ({
  UMB_WORKSPACE_PATH_PATTERN: {
    generateAbsolute: ({ sectionName, entityType }: { sectionName: string; entityType: string }) =>
      `section/${sectionName}/workspace/${entityType}`,
  },
}));

vi.mock("@umbraco-cms/backoffice/settings", () => ({ UMB_SETTINGS_SECTION_PATHNAME: "settings" }));

const getStatus = vi.fn();
vi.mock("../api/sdk.gen.js", () => ({
  getShorthandumbracocodefirstbackofficeStatus: (...args: unknown[]) => getStatus(...args),
}));

import CodeFirstDashboard, { CODE_FIRST_WORKSPACE_PATH } from "./code-first-dashboard";

type DashboardInternals = {
  status?: StatusResponse;
  error?: string;
  render: () => string;
  loadStatus: () => Promise<void>;
};

function createDashboard(): DashboardInternals {
  return new CodeFirstDashboard() as unknown as DashboardInternals;
}

function item(overrides: Partial<StatusItem>): StatusItem {
  return {
    kind: "DocumentType",
    alias: "article",
    name: "Article",
    folder: "/",
    status: "Unchanged",
    propertyCount: 0,
    ...overrides,
  } as StatusItem;
}

function status(overrides: Partial<StatusResponse> = {}): StatusResponse {
  return {
    definitionCount: 12,
    dataTypeCount: 0,
    documentTypeCount: 0,
    elementTypeCount: 0,
    mediaTypeCount: 0,
    memberTypeCount: 0,
    templateCount: 0,
    createdCount: 0,
    updatedCount: 0,
    unchangedCount: 12,
    skippedCount: 0,
    failedCount: 0,
    completedAt: "2026-11-11T10:00:00Z",
    hasReport: true,
    dataTypes: [],
    documentTypes: [],
    elementTypes: [],
    mediaTypes: [],
    memberTypes: [],
    templates: [],
    ...overrides,
  };
}

describe("Code First dashboard", () => {
  beforeEach(() => {
    getStatus.mockReset();
  });

  it("shows a loader and the link to the Code First workspace while loading", () => {
    // Arrange
    const dashboard = createDashboard();

    // Act
    const output = dashboard.render();

    // Assert
    expect(output).toContain("<uui-loader>");
    expect(output).toContain("href=section/settings/workspace/shorthand-code-first");
    expect(output).toContain("codeFirst_dashboardOpen");
    expect(CODE_FIRST_WORKSPACE_PATH).toBe("section/settings/workspace/shorthand-code-first");
  });

  it("shows the request-failed message when the status request fails", async () => {
    // Arrange
    getStatus.mockResolvedValue({ response: { ok: false, status: 403 }, data: undefined });
    const dashboard = createDashboard();

    // Act
    await dashboard.loadStatus();
    const output = dashboard.render();

    // Assert
    expect(getStatus).toHaveBeenCalledWith({ throwOnError: false });
    expect(dashboard.status).toBeUndefined();
    expect(output).toContain("codeFirst_statusRequestFailed(403)");
    expect(output).not.toContain("<uui-loader>");
  });

  it("shows the generic request-failed message when the request throws a non-error", async () => {
    // Arrange
    getStatus.mockRejectedValue("network down");
    const dashboard = createDashboard();

    // Act
    await dashboard.loadStatus();

    // Assert
    expect(dashboard.error).toBe("codeFirst_statusRequestFailedGeneric");
  });

  it("explains that there is no report yet before the first synchronization", async () => {
    // Arrange
    getStatus.mockResolvedValue({
      response: { ok: true, status: 200 },
      data: status({ hasReport: false, completedAt: "0001-01-01T00:00:00+00:00" }),
    });
    const dashboard = createDashboard();

    // Act
    await dashboard.loadStatus();
    const output = dashboard.render();

    // Assert
    expect(output).toContain("codeFirst_dashboardNoReport");
    expect(output).not.toContain("codeFirst_dashboardSynchronized");
  });

  it("shows one OK line with the definition count and completion time", () => {
    // Arrange
    const dashboard = createDashboard();
    dashboard.status = status();
    const completedAt = new Intl.DateTimeFormat("en", { dateStyle: "medium", timeStyle: "short" })
      .format(new Date("2026-11-11T10:00:00Z"));

    // Act
    const output = dashboard.render();

    // Assert
    expect(output).toContain(`codeFirst_dashboardSynchronized(12|${completedAt})`);
    expect(output).not.toContain("<uui-table");
    expect(output).not.toContain("codeFirst_dashboardProblems");
  });

  it("lists failed and skipped definitions, failed first, with the counts and the error", () => {
    // Arrange
    const dashboard = createDashboard();
    dashboard.status = status({
      failedCount: 1,
      skippedCount: 1,
      synchronizationError: "Database unavailable",
      definitions: [
        item({ kind: "DataType", alias: "heading", name: "Heading", status: "Skipped", message: "Owned elsewhere" }),
        item({ alias: "article", name: "Article", status: "Failed", message: "Composition missing" }),
        item({ alias: "home", name: "Home", status: "Unchanged" }),
      ],
    });

    // Act
    const output = dashboard.render();

    // Assert
    expect(output).toContain("codeFirst_dashboardProblems");
    expect(output).toContain("1 codeFirst_failed");
    expect(output).toContain("1 codeFirst_skipped");
    expect(output).toContain("Database unavailable");
    expect(output).toContain("codeFirst_dashboardSynchronizationError");
    expect(output).toContain("Composition missing");
    expect(output).toContain("Owned elsewhere");
    expect(output).toContain("codeFirst_kindDataType");
    expect(output).toContain('<small class="alias">heading</small>');
    expect(output).not.toContain("Home");
    expect(output.indexOf("Article")).toBeLessThan(output.indexOf("Heading"));
  });

  it("shows a synchronization error even when no definition failed", () => {
    // Arrange
    const dashboard = createDashboard();
    dashboard.status = status({ synchronizationError: "Synchronization is disabled" });

    // Act
    const output = dashboard.render();

    // Assert
    expect(output).toContain("codeFirst_dashboardProblems");
    expect(output).toContain("Synchronization is disabled");
    expect(output).not.toContain("<uui-table");
  });

  it("falls back to the per-kind lists when the combined list is missing", () => {
    // Arrange
    const dashboard = createDashboard();
    dashboard.status = status({
      failedCount: 1,
      templates: [item({ kind: "Template", alias: "master", name: "Master", status: "failed", message: "View missing" })],
    });

    // Act
    const output = dashboard.render();

    // Assert
    expect(output).toContain("codeFirst_kindTemplate");
    expect(output).toContain("codeFirst_statusFailed");
    expect(output).toContain("View missing");
  });
});
