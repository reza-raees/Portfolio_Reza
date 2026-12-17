# PLM workflow automation (VB.NET)

Scripts written for Infor PLM for Process (Optiva), which runs VB.NET code inside workflows and save events. They automate approval steps and keep product data consistent without manual work. Only the custom logic is included; the scripts need an Optiva environment to run.

| Script | What it does |
|---|---|
| Massive Allergens Calculation | Two chained workflows: the first loops over a list of formulas, the second recalculates each formula's allergen parameters from its ingredients (presence and maximum ppm). Used when a raw material changes and every affected product must be updated. |
| Massive Certification Calculation | Same two-step pattern for certification parameters, taking the most restrictive value across all ingredients. |
| Rollup Parameters | Rolls application and process parameters up from ingredients to the formula. |
| Automating Master Flag of a Formula | Assigns the master formula automatically and keeps manufacturing items of alternative formulas aligned with the approved version. |
| Automating the Extraction of Production Formulas from Master Formula | Retrieves and validates the default production formula linked to a master formula. |
| Automating Multiple Workflow Steps in One Script | Checks ingredient status and, for semi-finished formulas, generates the related finished-good formula and manufacturing item, copying validated parameters. |
| Automating 4-Decimal Logic for Ingredient Quantities | Rounds or truncates ingredient quantities according to unit of measure, so data sent to ERP respects its decimal rules. |
| Cross Contamination Matrix Line Updates | Rebuilds the cross-contamination matrix of a finished good from its work centres and semi-finished components. |
| Automatic Filling of an Item Extension Table | Fills item extension tables (core team, lab trial data) from master data on save. |
| Customized Workflow Developments | Custom additions to existing workflows: master flag and master facility rules, manufacturing item status and warehouses. |
| Managing User Security Codes for Project Changes | Temporarily unlocks and re-locks a project's security object during a controlled change. |
| Sending Notification for Pending Tasks | Scheduled workflow (triggered through Infor ION) that finds overdue approvals and notifies the responsible user or role with an HTML template. |
| Sending Email to the Skipped Roles | Notifies roles whose workflow step was skipped. |
