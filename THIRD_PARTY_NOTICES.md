# Third-party assets and packages

All visitor-facing assets are served locally. No fonts or scripts are fetched from third-party origins at runtime.

| Asset | Version/source | License |
| --- | --- | --- |
| Bootstrap grid CSS | 5.3.8, https://github.com/twbs/bootstrap | MIT, wwwroot/lib/bootstrap/LICENSE |
| Lucide SVG symbols (subset) | 0.468.0, https://github.com/lucide-icons/lucide | ISC, wwwroot/lib/lucide/LICENSE |
| Inter fonts | Google Fonts / Inter project, https://github.com/rsms/inter | SIL Open Font License, wwwroot/fonts/inter-OFL.txt |
| Playfair Display fonts | Google Fonts, https://github.com/clauseggers/Playfair | SIL Open Font License, wwwroot/fonts/playfairdisplay-OFL.txt |

Fonts were converted from the original TTF format to WOFF2 without subsetting or renaming the font families. Lucide symbols were selected and their SVG viewBox attributes retained for local use. Package dependencies and their transitive dependencies retain their respective NuGet package licenses; versions are declared in the project files.

Website photography is licensed under the Unsplash License. Source pages and local filenames are listed in docs/photography.md. The favicon and chevron are project vector assets.
