import fs from 'node:fs';
import path from 'node:path';

// Replaces the body of a code fence such as
//
//   ```csharp snippet="Site/Models/Documents/BlogPost.cs#blog-post"
//   ```
//
// with a region from one of the compiled sample projects in gh-pages/samples, so the code shown in the docs is the code that
// builds (with the source generator and analyzers) in CI. A region is delimited by
// `// <snippet:name>` and `// </snippet:name>` (`@* <snippet:name> *@` in Razor files). JSON has
// no comments, so include JSON files whole by leaving out `#name`. Marker lines of other regions inside the included text are removed and the
// result is dedented. A missing file or region fails the build.

export const samplesRoot = path.resolve(__dirname, '../../samples');

type Node = {
  type: string;
  lang?: string | null;
  meta?: string | null;
  value?: string;
  children?: Node[];
};

const snippetMeta = /(?:^|\s)snippet="([^"#]+)(?:#([^"]+))?"/;
const markerLine = /^\s*(?:\/\/|@\*|<!--)\s*<\/?snippet:[\w-]+>\s*(?:\*@|-->)?\s*$/;

function dedent(lines: string[]): string[] {
  const indents = lines
    .filter((line) => line.trim().length > 0)
    .map((line) => line.length - line.trimStart().length);
  const indent = indents.length > 0 ? Math.min(...indents) : 0;
  return lines.map((line) => line.slice(Math.min(indent, line.length - line.trimStart().length)));
}

export function readSnippet(file: string, region: string | undefined, root = samplesRoot): string {
  const fullPath = path.resolve(root, file);
  if (!fullPath.startsWith(root)) {
    throw new Error(`Snippet path "${file}" points outside gh-pages/samples.`);
  }

  if (!fs.existsSync(fullPath)) {
    throw new Error(`Snippet file "${file}" was not found in ${root}.`);
  }

  let lines = fs.readFileSync(fullPath, 'utf8').replace(/\r\n/g, '\n').split('\n');

  if (region) {
    const start = lines.findIndex((line) => line.includes(`<snippet:${region}>`));
    const end = lines.findIndex((line) => line.includes(`</snippet:${region}>`));
    if (start < 0 || end < 0 || end < start) {
      throw new Error(`Snippet region "${region}" was not found in "${file}".`);
    }

    lines = lines.slice(start + 1, end);
  }

  lines = lines.filter((line) => !markerLine.test(line));
  while (lines.length > 0 && lines[0].trim() === '') lines.shift();
  while (lines.length > 0 && lines[lines.length - 1].trim() === '') lines.pop();

  return dedent(lines).join('\n');
}

function visit(node: Node, file: string | undefined): void {
  if (node.type === 'code' && node.meta) {
    const match = snippetMeta.exec(node.meta);
    if (match) {
      try {
        node.value = readSnippet(match[1], match[2]);
      } catch (error) {
        throw new Error(`${file ?? 'unknown file'}: ${(error as Error).message}`);
      }

      node.meta = node.meta.replace(snippetMeta, '').trim() || null;
    }
  }

  node.children?.forEach((child) => visit(child, file));
}

export default function codeSnippets() {
  return (tree: Node, vfile: { path?: string }) => {
    visit(tree, vfile.path);
  };
}
