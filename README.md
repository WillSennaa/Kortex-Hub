# 🧠 Kortex Hub

> O Sistema Operacional integrado para a sua rotina pessoal.

O **Kortex Hub** é um aplicativo desenvolvido para centralizar as principais vertentes da organização diária em um único lugar: **Finanças, Treinos e Tarefas**. A ideia nasceu da necessidade de combater a fragmentação de dados gerada pelo uso de múltiplos aplicativos de produtividade.

---

## 📊 Pesquisa com o Público-Alvo

Antes do desenvolvimento, foi aplicada uma pesquisa exploratória com **13 pessoas**, a maioria trabalhadores CLT (8 de 13) entre 18 e 30 anos (9 de 13). Com essa amostra, os resultados indicam tendências, mas não têm valor estatístico ([detalhes, limitações e respostas abertas](Docs/Pesquisa/README.md)).

* **Áreas que já organizam com apps:** Finanças (11 de 13), Treinos (7), Tarefas diárias (6), Alimentação (4) e Estudos (3). Esses números orientaram a escolha dos três módulos do MVP.
* **Uso de vários apps:** 8 de 13 usam 2 ou mais aplicativos para gerenciar a rotina.
* **Interesse em um app centralizado:** 11 de 13 responderam "Sim", 2 "Talvez" e ninguém "Não". A pergunta apresentava a solução, o que tende a inflar as respostas positivas.
* **Incômodo:** 7 de 13 deram nota 4 ou 5 ao incômodo de usar vários apps. Porém, quem usa um app só se incomodou tanto ou mais do que quem usa vários (3 de 4 contra 4 de 8), então a fragmentação não aparece como causa clara.
* **Pedidos na pergunta aberta:** calendário ou visão por dia (3), que virou o Dashboard; registro rápido (2), que virou os atalhos da Home; integração com Google Agenda (3) e alimentação (3), que ficaram fora do MVP.

---

## 🎯 Requisitos do Sistema

O escopo do projeto foi desenhado focando em um MVP (Mínimo Produto Viável) robusto, refinado com base nos feedbacks qualitativos da pesquisa (como a necessidade de um calendário e atalhos rápidos de inserção).

A descrição completa de cada requisito está em [Requisitos](Docs/Requisitos/README.md).

### Requisitos Funcionais

| ID | Requisito |
| :--- | :--- |
| **RF01** | Gerir Usuários |
| **RF02** | Autenticar Acesso |
| **RF03** | Visualizar Central |
| **RF04** | Centralizar Dados |
| **RF05** | Gerir Finanças |
| **RF06** | Categorizar Transações |
| **RF07** | Gerir Rotinas de Treino |
| **RF08** | Registrar Treinos e Exercícios |
| **RF09** | Gerir Tarefas (To-Do) |
| **RF10** | Concluir Atividades |
| **RF11** | Backup na Conta Google |
| **RF12** | Comunicar com a Plataforma |
| **RF13** | Compartilhar Rotina |

### Requisitos Não-Funcionais

| ID | Requisito |
| :--- | :--- |
| **RNF01** | Desempenho de Interface |
| **RNF02** | Segurança de Dados |
| **RNF03** | Arquitetura de Software |
| **RNF04** | Persistência Local |
| **RNF05** | Temas Claro e Escuro |

---

## 🛡️ Controle de Qualidade (DoR / DoD)

Para garantir a qualidade das entregas no desenvolvimento solo, o projeto segue regras estritas de prontidão e conclusão:

> **Definition of Ready (DoR):** Uma tarefa só entra em desenvolvimento se o requisito estiver claro, o mapeamento de dados estruturado, o esboço da interface definido e a tarefa fragmentada para poucos dias de código.

> **Definition of Done (DoD):** Uma tarefa só é considerada concluída se o código estiver limpo/refatorado, testado manualmente no dispositivo/emulador, sem senhas ou chaves expostas e com a persistência no banco de dados validada.

---

## 📋 Product Backlog

Abaixo está o acompanhamento de evolução do produto, organizado por épicos de entrega de valor e habilitadores técnicos (*Technical Enablers*).

| ID | Épico | Item de Backlog | Critério de Aceite | Prioridade | Status |
| :--- | :--- | :--- | :--- | :---: | :---: |
| **PB-01** | Validação & Escopo | Validar público-alvo, requisitos (RF/RNF) e regras de qualidade (DoR/DoD) | Documento de requisitos e DoR/DoD finalizados no GitHub. | 🔴 Alta | ✅ Concluído |
| **PB-02** | Arquitetura & Dados | Modelar Casos de Uso, Diagrama de Classes e DER (3FN) | Diagramas validados e script DDL pronto para criação do banco. | 🔴 Alta | ✅ Concluído |
| **PB-03** | Experiência (UI/UX) | Criar protótipo navegável no Figma, Guia de Estilos e validar usabilidade | Fluxos principais testados com usuários e ajustes aplicados no Figma. | 🔴 Alta | ✅ Concluído |
| **PB-04** | Infra & Cloud | Configurar repositório GitHub e provisionar banco de dados no Supabase | Repositório estruturado e tabelas de conta e autenticação criadas no Supabase (schema `kortex`), acessadas só pela API. | 🔴 Alta | ✅ Concluído |
| **PB-05** | Núcleo da API (.NET) | Estruturar projeto Backend em C# / .NET e implementar endpoints core | API rodando, conectada ao Supabase e respondendo aos fluxos do MVP. | 🔴 Alta | 🚧 Em Andamento |
| **PB-06** | Confiabilidade API | Implementar testes unitários no Backend (`xUnit`) | Regras de negócio e serviços críticos cobertos e passando no build. | 🔴 Alta | 🚧 Em Andamento |
| **PB-07** | Persistência Offline | Implementar banco local `SQLite` no app com sistema de migrações | App cria/atualiza tabelas locais e salva dados sem depender de rede. | 🔴 Alta | 📌 A Fazer |
| **PB-08** | Interface Mobile | Desenvolver telas e fluxos no React Native (Expo) integrados ao SQLite/API | Telas fiéis ao Figma operando com dados locais e sincronizando com API. | 🔴 Alta | 📌 A Fazer |
| **PB-09** | Confiabilidade Mobile | Implementar testes unitários no Front-end (`Jest`/`RTL`) | Componentes principais e fluxos de estado testados e passando. | 🔴 Alta | 📌 A Fazer |
| **PB-10** | Segurança & Backup | Implementar backup cifrado e restauração via conta Google do usuário | Usuário consegue exportar arquivo criptografado pro Drive e restaurar. | 🔴 Alta | 📌 A Fazer |
| **PB-11** | Lançamento MVP | Executar testes de integração (offline/online) e homologação final | App testado em dispositivo Android real sem bugs bloqueantes. | 🟡 Média | 📌 A Fazer |

---

#### 📚 Documentação

* [Requisitos detalhados](Docs/Requisitos/README.md)
* [Regras de Negócio e ADRs](Docs/Regras_de_Negocio_e_ADR/README.md)
* [Dicionário de Dados e DDL](Docs/Dicionario_Dados_e_DDL/README.md)
* [Pesquisa com o público-alvo](Docs/Pesquisa/README.md)
* [Teste de Usabilidade: roteiro e resultados](Docs/Teste_de_Usabilidade/README.md)
* [Casos de Uso: diagrama e descrição dos atores e casos](Diagramas/Casos_de_Uso/README.md)
* [Diagrama de Classes e DER (Mermaid)](Diagramas/Classes_e_DER/README.md): [Classes](Diagramas/Classes_e_DER/README.md#1-diagrama-de-classes) · [DER](Diagramas/Classes_e_DER/README.md#2-der--modelo-entidade-relacionamento)
* [Protótipo e Guia de Estilos](Prototipo/README.md)
* [Backend: como rodar a API e lista de endpoints](Backend/README.md)

---

#### 🛠️ Stack Tecnológica
*   **Backend:** C# / .NET 10 (ASP.NET Core), EF Core, Clean Architecture
*   **Testes da API:** xUnit
*   **Banco de Dados (Nuvem — somente conta e autenticação):** Supabase (PostgreSQL)
*   **Banco de Dados (Local — dados dos módulos):** SQLite no dispositivo
*   **Backup:** Google Drive do usuário (OAuth)
*   **Mobile (Apenas Android no MVP):** React Native com Expo (JavaScript / TypeScript), builds pelo EAS
*   **Modelagem e Design:** Mermaid (diagramas no GitHub) / Figma

---

## 📈 Padronização de Commits

Este repositório segue estritamente as especificações do **Conventional Commits** para manter o histórico de evolução legível e profissional:
* `feat`: Novas funcionalidades.
* `fix`: Correções de bugs.
* `docs`: Alterações em documentações (como este README).
* `style`: Mudanças visuais ou de formatação que não alteram a lógica.
* `chore`: Atualizações de build, pacotes ou configurações gerais.
