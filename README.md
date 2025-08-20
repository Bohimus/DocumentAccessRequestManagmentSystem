# DocumentAccessRequestManagmentSystem

A simple document access request managment system (DARMS)

## Objective:
Design and implement a small but well-structured REST API for managing access requests
to internal documents. This assignment mimics a real-world enterprise scenario where
sensitive documents require an approval workflow.

## Business Requirements:

Actors:
- User – can request access to a document
- Approver – reviews and accepts/rejects requests
- (Optional) Admin – manages access

Use Cases:
1. A user submits an access request to a document, including:
	- Document Id
	- Reason for access
	- Requested access type (Read / Edit)
2. The approver sees a list of pending requests and can:
	- Approve or reject with a comment
3. The user can check the status of their requests

Technical Requirements:
- ASP.NET Core
- EF Core using SQLite or InMemory
- Minimum structure: API + Application logic layer
- Domain entities: AccessRequest, Decision, User, Document
- Use DTOs to decouple models from requests/responses
- At least one unit test for a meaningful logic scenario

Optional Enhancements (if you have time):
- WPF
- Authentication and role separation (User / Approver)
- Swagger docs
- CQRS
- Background job or event simulation (e.g., sending notification after approval)
