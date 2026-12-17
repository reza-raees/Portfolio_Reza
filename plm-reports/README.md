# PLM reports (VB.NET)

Custom logic for reports generated from Optiva product data. Each script fills or reshapes the report's XML data before it is rendered as PDF, Excel or XML. Report templates and system configuration are not included.

| Script | Output |
|---|---|
| Customized Formula Specification Report | PDF specification with dates, production sites, country of origin and notes, for a formula and its alternatives. |
| PDF Nutrition Fact Panel Report | Nutrition facts panel: values per serving with the required rounding rules. |
| PDF Certification Statement Reports | Certification statements (bioengineered, Prop 65, halal, vegetarian, GMO) derived from formula parameters. |
| PDF Formula Batch Report | Batch sheet with ingredients, active quantities, totals and the related finished good. |
| Excel Output Report BOM Explosion | Multi-level BOM explosion exported to Excel, sorted by level and component type. |
| Excel Output Items Parameters | Excel extract of item master data and parameters. |
| Single Project Report | PDF report of a project's data, generated through Infor IDM. |
| XML file Output report using Interface ION | Restructures a formula's XML into the format expected by the integration layer and publishes it through Infor ION. |
