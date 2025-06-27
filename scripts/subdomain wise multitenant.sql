update [OpenIddictApplications] set PostLogoutRedirectUris = '["http://localhost:4200", "http://{0}.localhost:4200"]', 
    RedirectUris = '["http://localhost:4200", "http://{0}.localhost:4200"]' where ClientId ='ClientPortal_App';

update [OpenIddictApplications] set 
    RedirectUris = '["https://localhost:44375/swagger/oauth2-redirect.html", "https://{0}.localhost:44375/swagger/oauth2-redirect.html"]'
    where ClientId ='ClientPortal_Swagger';