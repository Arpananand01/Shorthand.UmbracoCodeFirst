import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import { css, html, customElement, state } from "@umbraco-cms/backoffice/external/lit";
import { UMB_WORKSPACE_PATH_PATTERN } from "@umbraco-cms/backoffice/workspace";
import { UMB_SETTINGS_SECTION_PATHNAME } from "@umbraco-cms/backoffice/settings";
import type { StatusItem, StatusResponse } from "../types/code-first.types.js";
import { formatCompletedAt } from "../views/code-first-view.helpers.js";
import { CODE_FIRST_ENTITY_TYPE } from "../constants.js";
import {
  kindLocalizationKeys,
  loadCodeFirstStatus,
  statusLocalizationKeys,
} from "../views/code-first-status.js";

export const CODE_FIRST_WORKSPACE_PATH = UMB_WORKSPACE_PATH_PATTERN.generateAbsolute({
  sectionName: UMB_SETTINGS_SECTION_PATHNAME,
  entityType: CODE_FIRST_ENTITY_TYPE,
});

/**
 * Returns the failed and skipped definitions of a status report, failed ones first.
 */
export function getProblemItems(status: StatusResponse): StatusItem[] {
  const definitions = status.definitions ?? [
    ...status.dataTypes,
    ...status.documentTypes,
    ...status.elementTypes,
    ...status.mediaTypes,
    ...status.memberTypes,
    ...status.templates,
    ...(status.languages ?? []),
    ...(status.webhooks ?? []),
  ];
  const failed = definitions.filter((item) => item.status.toLowerCase() === "failed");
  const skipped = definitions.filter((item) => item.status.toLowerCase() === "skipped");
  return [...failed, ...skipped];
}

/**
 * Whether the last synchronization finished without failed or skipped definitions and without an error.
 */
export function isSynchronizationHealthy(status: StatusResponse): boolean {
  return status.hasReport
    && status.failedCount === 0
    && status.skippedCount === 0
    && !status.synchronizationError;
}

@customElement("shorthand-code-first-dashboard")
export default class ShorthandCodeFirstDashboardElement extends UmbLitElement {
  @state()
  private status?: StatusResponse;

  @state()
  private error?: string;

  connectedCallback(): void {
    super.connectedCallback();
    void this.loadStatus();
  }

  private async loadStatus(): Promise<void> {
    const result = await loadCodeFirstStatus(this.localize);
    if (result.status) {
      this.status = result.status;
    } else {
      this.error = result.error;
    }
  }

  override render() {
    return html`
      <uui-box headline=${this.localize.term("codeFirst_dashboardHeadline")}>
        <uui-button
          slot="header-actions"
          look="secondary"
          compact
          href=${CODE_FIRST_WORKSPACE_PATH}
          label=${this.localize.term("codeFirst_dashboardOpen")}
        ></uui-button>
        ${this.renderContent()}
      </uui-box>
    `;
  }

  private renderContent() {
    if (this.error) {
      return html`<p class="error">${this.error}</p>`;
    }

    const status = this.status;
    if (!status) {
      return html`<uui-loader></uui-loader>`;
    }

    if (!status.hasReport) {
      return html`<p class="pending">${this.localize.term("codeFirst_dashboardNoReport")}</p>`;
    }

    const completedAt = formatCompletedAt(status.completedAt, this.localize.lang());
    if (isSynchronizationHealthy(status)) {
      return html`
        <p class="ok">
          <uui-icon name="icon-check"></uui-icon>
          ${this.localize.term("codeFirst_dashboardSynchronized", status.definitionCount, completedAt)}
        </p>
      `;
    }

    const problems = getProblemItems(status);
    return html`
      <p class="problems">
        ${this.localize.term("codeFirst_dashboardProblems", completedAt)}
      </p>
      <div class="counts">
        <uui-tag color=${status.failedCount > 0 ? "danger" : "default"} look="secondary">
          ${status.failedCount} ${this.localize.term("codeFirst_failed")}
        </uui-tag>
        <uui-tag color=${status.skippedCount > 0 ? "warning" : "default"} look="secondary">
          ${status.skippedCount} ${this.localize.term("codeFirst_skipped")}
        </uui-tag>
      </div>
      ${status.synchronizationError
        ? html`
            <p class="error">
              <strong>${this.localize.term("codeFirst_dashboardSynchronizationError")}:</strong>
              ${status.synchronizationError}
            </p>
          `
        : ""}
      ${problems.length > 0
        ? html`
            <uui-table class="problem-table">
              <uui-table-head>
                <uui-table-head-cell>${this.localize.term("codeFirst_status")}</uui-table-head-cell>
                <uui-table-head-cell>${this.localize.term("codeFirst_kind")}</uui-table-head-cell>
                <uui-table-head-cell>${this.localize.term("codeFirst_name")}</uui-table-head-cell>
                <uui-table-head-cell>${this.localize.term("codeFirst_dashboardMessage")}</uui-table-head-cell>
              </uui-table-head>
              ${problems.map((item) => this.renderProblem(item))}
            </uui-table>
          `
        : ""}
    `;
  }

  private renderProblem(item: StatusItem) {
    const failed = item.status.toLowerCase() === "failed";
    return html`
      <uui-table-row>
        <uui-table-cell>
          <uui-tag color=${failed ? "danger" : "warning"} look="primary">
            ${this.localizeKnownValue(item.status.toLowerCase(), statusLocalizationKeys)}
          </uui-tag>
        </uui-table-cell>
        <uui-table-cell>${this.localizeKnownValue(item.kind, kindLocalizationKeys)}</uui-table-cell>
        <uui-table-cell>
          ${item.name || item.alias}
          ${item.name && item.alias && item.name !== item.alias
            ? html`<small class="alias">${item.alias}</small>`
            : ""}
        </uui-table-cell>
        <uui-table-cell>${item.message ?? ""}</uui-table-cell>
      </uui-table-row>
    `;
  }

  private localizeKnownValue(value: string, keys: Record<string, string>): string {
    return Object.prototype.hasOwnProperty.call(keys, value) ? this.localize.term(keys[value]) : value;
  }

  static override styles = css`
    :host {
      display: block;
      padding: var(--uui-size-layout-1);
    }

    p {
      margin: 0 0 var(--uui-size-space-4);
    }

    p:last-child {
      margin-bottom: 0;
    }

    .ok {
      display: flex;
      align-items: center;
      gap: var(--uui-size-space-2);
      color: color-mix(in srgb, var(--uui-color-positive) 55%, var(--uui-color-text));
    }

    .error {
      color: color-mix(in srgb, var(--uui-color-danger) 55%, var(--uui-color-text));
      white-space: pre-wrap;
    }

    .counts {
      display: flex;
      flex-wrap: wrap;
      gap: var(--uui-size-space-2);
      margin-bottom: var(--uui-size-space-4);
    }

    .alias {
      display: block;
      color: var(--uui-color-text-alt);
    }
  `;
}

declare global {
  interface HTMLElementTagNameMap {
    "shorthand-code-first-dashboard": ShorthandCodeFirstDashboardElement;
  }
}
