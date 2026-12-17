# SQL scripts (SQL Server)

Queries and updates on the Optiva database, used for reporting, data quality checks and mass updates.

| Script | What it does |
|---|---|
| TDS report data from database to be launched in the DataLake | Builds a flat dataset of technical data sheet content (nutrition, allergens, certifications, parameters) for loading into a data lake. |
| Extracting the data in TDS report | Pivots document and parameter data into columns for the technical data sheet. |
| Extraction of Formulas with their related parameters value | Exports formulas with enumerated and numeric parameter values and their labels. |
| Certifications Calculation / Update Certification Params Calculation | Calculates formula certification values from item-level and formula-level data, as a check and as an update. |
| Recalc Allergen_egg / UPDATE Recalc Allergen_EGG | Same approach for an allergen parameter: check first, then update. |
| Quantity Decimal Updates | Finds and corrects ingredient quantities with too many decimals, by unit of measure, and flags the related items. |
| Safe Update of a parameter's attribute in a table | Controlled update of a parameter attribute with checks before and after. |
| Adding Warehouses of Manufacturing Items Related to a Formula | Lists the warehouses to add to manufacturing items linked to a formula. |
| User Reminder Notification | Finds approvals that have passed their time limit, used by the pending-task notification workflow. |
