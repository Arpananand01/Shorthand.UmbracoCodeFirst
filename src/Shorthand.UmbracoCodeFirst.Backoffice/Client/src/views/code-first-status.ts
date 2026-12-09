import type { UmbLocalizationController } from "@umbraco-cms/backoffice/localization-api";
import { getShorthandumbracocodefirstbackofficeStatus } from "../api/sdk.gen.js";
import type { StatusResponse } from "../types/code-first.types.js";

export const statusLocalizationKeys: Record<string, string> = {
  created: "codeFirst_statusCreated",
  updated: "codeFirst_statusUpdated",
  unchanged: "codeFirst_statusUnchanged",
  skipped: "codeFirst_statusSkipped",
  failed: "codeFirst_statusFailed",
  pending: "codeFirst_statusPending",
};

export const kindLocalizationKeys: Record<string, string> = {
  DataType: "codeFirst_kindDataType",
  DocumentType: "codeFirst_kindDocumentType",
  MediaType: "codeFirst_kindMediaType",
  MemberType: "codeFirst_kindMemberType",
  Template: "codeFirst_kindTemplate",
  Property: "codeFirst_kindProperty",
  Group: "codeFirst_kindGroup",
  Tab: "codeFirst_kindTab",
  Composition: "codeFirst_kindComposition",
  Language: "codeFirst_kindLanguage",
  Webhook: "codeFirst_kindWebhook",
};

export type StatusLoadResult =
  | { status: StatusResponse; error?: undefined }
  | { status?: undefined; error: string };

/**
 * Loads the code-first status and turns a failed request into a localized error message.
 */
export async function loadCodeFirstStatus(
  localize: Pick<UmbLocalizationController, "term">,
): Promise<StatusLoadResult> {
  try {
    const result = await getShorthandumbracocodefirstbackofficeStatus({ throwOnError: false });

    const data = result.data as StatusResponse | undefined;
    const responseStatus = result.response?.status ?? 0;
    if (!result.response?.ok || !data) {
      return { error: localize.term("codeFirst_statusRequestFailed", responseStatus) };
    }

    return { status: data };
  } catch (error) {
    return {
      error: error instanceof Error
        ? error.message
        : localize.term("codeFirst_statusRequestFailedGeneric"),
    };
  }
}
