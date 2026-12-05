Atlas Taskflow is a warehouse designed task manager. It tracks tasks tied to SKUs, the employee assigned, the storage bin, and whether the task needs reconciliation.
It features standard CRUD (create, read, update, delete) operations as well as task completion and task search.
This program is useful for solving bin discrepancy issues inside a warehouse. Say a SKU ends up in bin 3 when it's supposed to found in bin 2, this program allows this issue to be marked and reconciled.
To get started download the solution, uzip it and launch it locally with your own database. Register an account then run this SQL statement to assign it the "Admin" role:
"INSERT INTO AspNetUserRoles (UserId, RoleId)
SELECT u.Id, r.Id
FROM AspNetUsers u, AspNetRoles r
WHERE u.Email = 'person@example.com' AND r.Name = 'Admin';"
Replace placeholder information with your own. Statement can be changed from Admin to Manager as well. Default role will be the User.
