# 🎨 Protótipo e Guia de Estilos — Kortex Hub

Protótipo de alta fidelidade feito no Figma (ADR-03), com tema claro e escuro.

| Arquivo | Conteúdo |
| :--- | :--- |
| `KortexHub.fig` | Protótipo navegável (páginas "Prototipo (Claro)" e "Prototipo (Escuro)") |
| `LogoMenus_Kortex.svg` / `.png` / `.json` | Logo usada nos menus (o `.json` é a versão Lottie) |
| `LogoSplash_Kortex.png` / `LogoSplashSemCor_Kortex.svg` | Logo da Splash Screen |
| `SplashScreenKortex.json` | Animação Lottie da Splash Screen |

**Sumário:** [Tema Claro](#-color-styles--tema-claro) · [Tema Escuro](#-color-styles--tema-escuro) · [Tokens de Layout](#-tokens-de-layout) · [Text Styles](#-text-styles)

---

## 🎨 Color Styles — Tema Claro

Variáveis "KortexHub / Tema Claro".

### Texto

| Token | Cor | Uso |
| :--- | :---: | :--- |
| Text / Primary | `#1E1B4B` | Textos principais, títulos e ícones padrão. |
| Text / Secondary | `#4A5280` | Textos de apoio (subtítulos, legendas, abas não ativas) e texto de botões desabilitados. |
| Text / Placeholder | `#5C6596` | Placeholder dos campos de entrada (inputs). |
| Text / On Primary | `#FFFFFF` | Texto e ícones sobre fundo de ação (botões primários, header com fundo azul). |

### Fundo e Superfície

| Token | Cor | Uso |
| :--- | :---: | :--- |
| Background / App (Fundo da Tela) | `#C6D3FA` | Cor de fundo de todas as telas (Login, Cadastro, Home, módulos etc.). |
| Surface / Default (Cards) | `#F8FAFF` | Cards padrão (resumo, contas, categorias, treinos, atividades); dias não selecionados da lista de dias; barra de navegação inferior e abas dos módulos; fundo de botões secundários, destrutivos e campos de entrada. |
| Border / Default | `#A3B3EE` | Borda dos cards, da barra de navegação, das abas e dos dias não selecionados; também usada como fundo dos divisores dos menus (Menu Lateral, Configurações, Menu Dados, Notificações). |

### Ação

| Token | Cor | Uso |
| :--- | :---: | :--- |
| Action / Primary | `#3451D1` | Botões primários (Novo registro, Iniciar treino, Adicionar atividade, + Nova Pasta, Salvar, Login etc.); card do dia selecionado (fundo e borda); item ativo da navegação inferior e das abas (texto/ícone); borda dos inputs em foco e opções selecionadas (Chip, Segmentado). |
| Action / Text | `#3451D1` | Links de texto (Recuperar Senha, + Nova Pasta, Editar Rotina, Registrar, Reenviar); texto e borda de botões secundários e de texto (Cancelar, Cadastre-se, Restaurar backup). |
| Disabled / Background | `#B3C0EC` | Fundo de botões desabilitados. |
| Disabled / Text | `#4A5280` | Texto de botões desabilitados. |

> No tema claro, Action / Text tem o mesmo valor de Action / Primary; existe separada porque no tema escuro o link precisa de um azul mais claro para ser legível.

### Semânticas

| Token | Cor | Uso |
| :--- | :---: | :--- |
| Status / Success (Entradas) | `#15803D` | Indicador positivo, entradas financeiras, treino/atividade concluída. |
| Status / Success Subtle | `#E3F5EA` | Fundo suave de itens positivos (ícone de entrada nos menus). |
| Status / Error (Saídas) | `#C62828` | Indicador negativo, despesas/saídas, input com erro, botão destrutivo, "Sair", treino/atividade em falta. |
| Status / Error Subtle | `#FDE8E8` | Fundo suave de itens negativos (badge "Alta", chip de saída). |
| Status / Warning | `#B45309` | Alertas/avisos. |

### Gráficos (Categorias de Gastos)

| Token | Cor |
| :--- | :---: |
| Chart / Alimentação | `#B45309` |
| Chart / Transporte | `#0E7490` |
| Chart / Lazer | `#3451D1` |
| Chart / Outros | `#7E22CE` |

### Paleta de Seleção

Cores escolhíveis para Contas, Categorias e Pastas.

| 01 | 02 | 03 | 04 | 05 |
| :---: | :---: | :---: | :---: | :---: |
| `#EF4444` | `#F97316` | `#F59E0B` | `#10B981` | `#06B6D4` |
| **06** | **07** | **08** | **09** | **10** |
| `#3B82F6` | `#6366F1` | `#8B5CF6` | `#EC4899` | `#78350F` |
| **11** | **12** | **13** | **14** | **15** |
| `#6B7280` | `#14B8A6` | `#D9D9D9` | `#A5B4FC` | `#4F46E5` |

---

## 🌙 Color Styles — Tema Escuro

Variáveis "KortexHub / Tema Escuro".

**Como funciona no protótipo:** o plano Starter do Figma permite só 1 modo por coleção, por isso o tema escuro é uma coleção separada, com as **mesmas** variáveis de cor e os mesmos nomes. A página "Prototipo (Escuro)" é uma cópia da página "Prototipo (Claro)" em que as variáveis foram trocadas pelas da coleção Tema Escuro (painel Selection colors). Mudanças de tela precisam ser feitas nas duas páginas. No app, o tema segue o sistema na primeira abertura e depois a escolha em Configurações → Modo Noturno (RNF05, RN40).

Todos os pares de texto/fundo abaixo foram conferidos com contraste WCAG AA (texto normal ≥ 4,5:1; bordas e elementos gráficos ≥ 3:1).

### Texto

| Token | Cor | Uso |
| :--- | :---: | :--- |
| Text / Primary | `#E8EBFF` | Textos principais, títulos e ícones padrão (15,6:1 sobre o fundo). |
| Text / Secondary | `#A9B1D6` | Textos de apoio, legendas e abas não ativas. |
| Text / Placeholder | `#8F98C4` | Placeholder dos campos de entrada. |
| Text / On Primary | `#FFFFFF` | Texto e ícones sobre fundo de ação (botões primários, header azul). |

### Fundo e Superfície

| Token | Cor | Uso |
| :--- | :---: | :--- |
| Background / App (Fundo da Tela) | `#0F1226` | |
| Surface / Default (Cards, barra de navegação, campos) | `#1A1F3A` | |
| Border / Default | `#5A68A8` | Bordas de cards, campos e divisores (3,1:1 sobre a superfície). No escuro, as sombras quase não aparecem; a borda é o que separa os cards do fundo. |

### Ação

| Token | Cor | Uso |
| :--- | :---: | :--- |
| Action / Primary | `#4C66E8` | Mesmo uso do tema claro. É mais escura que um azul "neon" de propósito: o texto branco dos botões precisa de 4,8:1 de contraste. |
| Action / Text | `#8FA2FF` | Links e texto/borda de botões secundários e de texto (o azul de Action / Primary ficaria ilegível como texto sobre o fundo escuro). |
| Disabled / Background | `#2A3052` | |
| Disabled / Text | `#8F98C4` | |

### Semânticas

| Token | Cor |
| :--- | :---: |
| Status / Success (Entradas) | `#4ADE80` |
| Status / Success Subtle | `#12301F` |
| Status / Error (Saídas) | `#F87171` |
| Status / Error Subtle | `#3A1A1F` |
| Status / Warning | `#FBBF24` |

### Gráficos (Categorias de Gastos)

| Token | Cor |
| :--- | :---: |
| Chart / Alimentação | `#E8956A` |
| Chart / Transporte | `#38BDF8` |
| Chart / Lazer | `#8FA2FF` |
| Chart / Outros | `#C084FC` |

### Observações

* **Paleta de Seleção:** mesmos 15 valores do tema claro (são cores escolhidas pelo usuário para contas, categorias e pastas).
* **Iguais nos dois temas:** tokens de layout, tipografia, paleta de seleção, sombras e o fundo preto translúcido das sobreposições (modais e bottom sheets).
* **Logos:** as versões vetoriais (`LogoMenus_Kortex.svg` / `.json` e `LogoSplashSemCor_Kortex.svg`) têm um único preenchimento; no tema escuro use Text / Primary (`#E8EBFF`) sobre o fundo e Text / On Primary (`#FFFFFF`) sobre o header azul.

---

## 📐 Tokens de Layout

| Token | Valor |
| :--- | :---: |
| Spacing / Unit | 8px |
| Spacing / Page | 16px |
| Spacing / Card Gap | 12px |
| Spacing / Padding | 16px |
| Radius / Card | 16px |
| Radius / Control | 12px |
| Size / Control (altura de botões e inputs) | 48px |

---

## 🔤 Text Styles

Tipografia — família **Inter**. Escala base (variáveis `type/*`): Title 24 · Section 18 · Body 16 · Support 14 · Minimum 12.

### Títulos

| Estilo | Fonte | Uso |
| :--- | :--- | :--- |
| Title / Página e Valores de Destaque | Inter Bold · 24px | Títulos do header (Nova Despesa, Nova Categoria) e saldo total (R$ 8.450,00). |
| Section / Título de Seção | Inter Semi Bold · 18px | Ex.: Balanço Mensal, Minhas Contas, Minhas Pastas, Frequência de Treinos. |
| Section / Título de Seção (Destaque) | Inter Bold · 18px | Ex.: Histórico de Transações, Histórico Recente, Pastas de Rotinas. |
| Subtitle / Telas de Acesso | Inter Semi Bold · 16px | Textos de boas-vindas e instruções (Login, Cadastro, Confirmar E-mail, Nova Senha, Novo E-mail) e mês/ano em destaque. |
| Header / Mês e Ano (Calendário) | Inter Semi Bold · 16px | |
| Date / Dia Selecionado — número | Inter Bold · 16px | |
| Date / Dia Selecionado — abreviação do dia da semana | Inter Medium · 12px | |
| Date / Demais Dias — número | Inter Regular · 16px | |
| Date / Demais Dias — abreviação do dia da semana | Inter Regular · 12px | |

### Corpo

| Estilo | Fonte | Uso |
| :--- | :--- | :--- |
| Body / Padrão | Inter Regular · 16px | Dias e meses do calendário, opções de listas/seleção, texto digitado nos inputs. |
| Body / Destaque (Cards de Exercício e Itens de Menu) | Inter Medium · 16px | Valores de séries (KG/reps), itens de menu suspenso. |
| Body / Nome de Item | Inter Bold · 16px | Nome de exercícios e títulos de cards. |
| Resumo / Cards — títulos | Inter Bold · 14px | Ex.: datas agrupadas (Hoje - 18 de Agosto), valores (+R$ 5.000,00 / -R$ 3.200,00). |
| Resumo / Cards — rótulos e itens de menu | Inter Medium · 14px | Nomes de campos, itens do Menu Lateral, Menu Dados e Notificações. |
| Resumo / Cards — texto secundário | Inter Regular · 14px | Descrições, metas e recordes (Meta: 85.0 kg, Criado por você). |
| Dados / Apoio | Inter Regular · 12px | Legendas, subtítulos de tarefas, "Melhor Série", "Entradas/Saídas", "3 contas cadastradas". |
| Label / Destaque Pequeno | Inter Bold · 12px | Cabeçalhos de tabela (SÉRIE, KG, REPS), badges e valores por categoria. |

### Botões

| Estilo | Fonte |
| :--- | :--- |
| Button / Primário e Secundário | Inter Semi Bold · 14px (variações com Bold · 14px e Bold · 16px em alguns botões) |
| Button / Texto (Cancelar) e Destrutivo | Inter Medium · 14px |
| Button / Link (Esqueceu a Senha?, Recuperar Senha) | Inter Semi Bold · 12px |

### Navegação

| Estilo | Fonte |
| :--- | :--- |
| Navigation / Barra Inferior — Item Ativo | Inter Semi Bold · 12px (cor Action / Primary `#3451D1`) |
| Navigation / Barra Inferior — Itens Inativos | Inter Medium · 12px (cor Text / Primary `#1E1B4B`) |
| Navigation / Abas do Módulo (Resumo, Transações, Contas, Categorias) | Inter Semi Bold · 12px |

### Ícones / Emojis

| Estilo | Fonte |
| :--- | :--- |
| Emoji de Card (Contas, Categorias) | Inter Regular · 24px |
| Emoji de Pasta | Inter Regular · 18px |
