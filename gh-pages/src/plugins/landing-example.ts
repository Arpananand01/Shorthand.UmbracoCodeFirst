import type { LoadContext, Plugin } from '@docusaurus/types';
import { readSnippet } from '../remark/code-snippets';

export type LandingExampleOptions = {
  /** Snippet path relative to gh-pages/samples, optionally with `#region`, like the `snippet` code fence meta. */
  snippet: string;
  /** Title shown above the code. */
  title: string;
};

export type LandingExampleData = {
  title: string;
  code: string;
};

// Makes one compiled snippet from the sample projects available to the landing page
// (src/components/landingExample.ts) as global plugin data.
export default function landingExamplePlugin(_context: LoadContext, options: LandingExampleOptions): Plugin<LandingExampleData> {
  return {
    name: 'landing-example',
    async loadContent() {
      const [file, region] = options.snippet.split('#');
      return { title: options.title, code: readSnippet(file, region) };
    },
    async contentLoaded({ content, actions }) {
      actions.setGlobalData(content);
    },
  };
}
