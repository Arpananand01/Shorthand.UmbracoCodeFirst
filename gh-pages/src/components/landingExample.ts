import { usePluginData } from '@docusaurus/useGlobalData';
import type { LandingExampleData } from '../plugins/landing-example';

// The example on the landing page: a compiled snippet (configured in docusaurus.config.ts) next to a
// screenshot of what it produces in the backoffice.
export function useLandingExample() {
  const data = usePluginData('landing-example') as LandingExampleData;
  return {
    ...data,
    screenshot: '/img/screenshots/data-type-heading.png',
    screenshotAlt: 'The Heading Data Type declared by the code, as it appears in the Umbraco backoffice',
    caption: 'The Heading Data Type in Settings › Data Types after startup synchronization.',
  };
}
