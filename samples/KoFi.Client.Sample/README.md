# KoFi.Client.Sample

Receives Ko-fi webhooks and prints them.

```bash
cd samples/KoFi.Client.Sample
dotnet user-secrets set "KoFi:VerificationToken" "<value>"
dotnet run --urls http://localhost:5201
```

Ko-fi needs a public address. A tunnel gives one, for example with [dev tunnels](https://aka.ms/devtunnels/docs):

```bash
devtunnel host -p 5201 --allow-anonymous
```

Enter `https://<tunnel>/webhooks/kofi` on [ko-fi.com/manage/webhooks](https://ko-fi.com/manage/webhooks) and press one of its test buttons. The
verification token is on the same page under Advanced.
