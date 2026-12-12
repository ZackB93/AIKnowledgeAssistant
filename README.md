::: {align="center"}
# KnowledgeAssistant

### AI-powered knowledge assistant built with .NET 10, Blazor, SQL Server and RAG. Hosted on Microsoft Azure.

```{=html}
<p>
```
`<img src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET 10">`{=html}
`<img src="https://img.shields.io/badge/Blazor-Server-512BD4?style=flat-square&logo=blazor&logoColor=white" alt="Blazor">`{=html}
`<img src="https://img.shields.io/badge/SQL%20Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white" alt="SQL Server">`{=html}
`<img src="https://img.shields.io/badge/OpenAI-412991?style=flat-square&logo=openai&logoColor=white" alt="OpenAI">`{=html}
`<img src="https://img.shields.io/badge/Azure-0078D4?style=flat-square&logo=microsoftazure&logoColor=white" alt="Azure">`{=html}
`<img src="https://img.shields.io/badge/RAG-194A8C?style=flat-square" alt="RAG">`{=html}
`<img src="https://img.shields.io/badge/xUnit-512BD4?style=flat-square&logo=xunit&logoColor=white" alt="xUnit">`{=html}
```{=html}
</p>
```
```{=html}
<p>
```
A practical full-stack .NET application exploring AI integration,
document retrieval, authentication, asynchronous processing and modern
application architecture hosted on Microsoft Azure.
```{=html}
</p>
```
:::

------------------------------------------------------------------------

## Contents

           Section
  -------- -----------------------------------------
   **01**  [Overview](#01--overview)
   **02**  [Azure](#02--azure)
   **03**  [Technology Used](#03--technology-used)
   **04**  [File Structure](#04--file-structure)
   **05**  [Screenshots](#05--screenshots)
   **06**  [Features](#06--features)
   **07**  [Trade Offs](#07--trade-offs)
   **08**  [TODO](#08--todo)

------------------------------------------------------------------------

## 01 · Overview

KnowledgeAssistant is a full-stack application built to explore how
modern .NET applications can integrate AI with a private knowledge base.

Users can upload documents, process them into searchable chunks and ask
questions through an AI chat interface. Relevant document content is
retrieved and provided to the AI model as context before generating a
response. The RAG pipeline also includes relevance filtering, context
assessment and response grounding validation to help reduce unsupported
answers.

The project also includes authentication, role-based authorisation,
document management, chat history, background processing and automated
testing.

The main goal is to demonstrate practical **.NET + AI development**
rather than build a large production platform.

------------------------------------------------------------------------

## 08 · TODO

The remaining planned improvements are focused on completing the Azure
integration:

-   [ ] **Azure Blob Storage:** Store original uploaded documents in
    Blob Storage, retain their storage references in SQL Server and
    support authorised document downloads.
-   [ ] **Azure Service Bus:** Replace RabbitMQ with Azure Service Bus
    for asynchronous message processing, including background consumers
    and failure handling.
-   [ ] **Final review:** Test the complete document upload, storage,
    download and messaging workflows, then update the documentation.

------------------------------------------------------------------------
