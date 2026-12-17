# Portfolio – Reza Raees

Engineer working on Product Lifecycle Management (PLM) and product data in manufacturing. This repository collects a selection of my academic projects and of the PLM automation, reporting and data work I developed as a PLM Consultant and Software Developer at Sinfo-One, shared with the company's permission. Client names and system addresses have been removed or replaced with generic placeholders.

---

## Academic projects (MSc Communication Engineering, University of Parma)

### Machine learning: clustering and classification (`academic-projects/machine-learning-pattern-recognition`)
Final assignment for Machine Learning for Pattern Recognition (grade 30/30). K-Means clustering and supervised classification on data drawn from two Gaussian distributions, including a robustness study with increased variance, plus pattern visualisation in MATLAB. Includes the full report.

### Optical link SNR simulation (`academic-projects/optical-link-snr-simulation`)
MATLAB (Optilux) study of SNR in a multi-span dispersion-managed optical link: effect of launch power and number of spans, and the optimal power-span product under nonlinear impairments and ASE noise. Includes the full report.

---

## PLM work (Infor PLM for Process / Optiva, VB.NET and SQL)

### Workflow automation (`plm-workflow-automation`)
VB.NET scripts that automate approval workflows and keep product data consistent, for example:
- mass recalculation of allergen and certification data across all products affected by a raw material change
- roll-up of parameters through the formula structure
- extraction of production formulas from master formulas
- notifications for pending tasks and skipped approval roles

### Object creation rules (`plm-object-creation-rules`)
Logic applied when new objects are created automatically, such as handling alternative ingredients.

### Reports (`plm-reports`)
PDF, Excel and XML outputs generated from PLM data: formula specifications, nutrition fact panels, certification statements, BOM explosion, and XML output through Infor ION.

### API integration (`plm-api-integration`)
VB.NET clients for the Infor IDM REST API (OAuth2 token authentication):
- generating reports for an on-premise installation
- searching a stored report by name with an IDM query, extracting its PID from the XML response and deleting it

### SQL scripts (`sql-scripts`)
SQL Server scripts for data extraction (including data prepared for a data lake), mass updates with safety checks, calculation of allergens and certifications, and user reminder queries.

---

## Contact
- Email: reza.raeesi92@gmail.com
- [LinkedIn](https://www.linkedin.com/in/reza-raees-96b095209)
