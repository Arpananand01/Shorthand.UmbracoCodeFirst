export type LayoutItem = {
  alias: string;
  name: string;
  sortOrder: number;
};

export type StatusProperty = {
  alias: string;
  name: string;
  dataTypeAlias: string;
  dataTypeKey?: string | null;
  description?: string;
  groupAlias?: string;
  groupName?: string;
  tabAlias?: string;
  tabName?: string;
  sortOrder: number;
  mandatory: boolean;
  validationExpression?: string;
  validationMessage?: string;
  labelOnTop: boolean;
  variations?: string | null;
  isSensitive?: boolean;
  memberCanEdit?: boolean;
  memberCanView?: boolean;
  mandatoryMessage?: string | null;
};

export type LanguageStatus = {
  isDefault: boolean;
  isMandatory: boolean;
  fallbackIsoCode?: string | null;
};

export type WebhookStatus = {
  events: string[];
  contentTypeAliases: string[];
  enabled: boolean;
};

export type StatusItem = {
  kind: string;
  alias: string;
  name: string;
  folder: string;
  description?: string;
  icon?: string;
  allowAsRoot: boolean;
  allowInLibrary: boolean;
  defaultTemplateAlias?: string;
  allowedTemplateAliases: string[];
  allowedChildAliases: string[];
  variations?: string;
  collection?: { list: boolean; grid: boolean; pageSize: number } | null;
  historyCleanup?: {
    preventCleanup: boolean;
    keepAllVersionsNewerThanDays?: number | null;
    keepLatestVersionPerDayForDays?: number | null;
  } | null;
  compositionAliases: string[];
  groups: LayoutItem[];
  tabs: LayoutItem[];
  editorAlias?: string;
  editorUiAlias?: string;
  isElement: boolean;
  propertyCount: number;
  status: string;
  message?: string;
  backofficeUrl?: string;
  generatedSourceId?: string | null;
  language?: LanguageStatus | null;
  webhook?: WebhookStatus | null;
  properties: StatusProperty[];
};

export type GeneratedSource = {
  fileName: string;
  content: string;
  isOriginal?: boolean;
};

export type StatusResponse = {
  version?: string | null;
  definitionCount: number;
  dataTypeCount: number;
  documentTypeCount: number;
  elementTypeCount: number;
  mediaTypeCount: number;
  memberTypeCount: number;
  templateCount: number;
  createdCount: number;
  updatedCount: number;
  unchangedCount: number;
  skippedCount: number;
  failedCount: number;
  completedAt: string;
  hasReport: boolean;
  synchronizationError?: string;
  dataTypes: StatusItem[];
  documentTypes: StatusItem[];
  elementTypes: StatusItem[];
  mediaTypes: StatusItem[];
  memberTypes: StatusItem[];
  templates: StatusItem[];
  languageCount?: number;
  languages?: StatusItem[];
  webhookCount?: number;
  webhooks?: StatusItem[];
  definitions?: StatusItem[];
};

export type CleanupItem = {
  key: string;
  kind: string;
  alias: string;
  name: string;
  parentAlias?: string | null;
  parentKind?: string | null;
};

export type CleanupResponse = {
  items: CleanupItem[];
};

export type CleanupResult = {
  removedCount: number;
  removed: CleanupItem[];
  failed: { item: CleanupItem; message: string }[];
  skipped: { key: string; item: CleanupItem | null; reason: string }[];
};
