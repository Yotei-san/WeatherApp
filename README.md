# 🌤️ Weather App

Um aplicativo que consome uma API pública de clima e exibe informações meteorológicas, perfeito para iniciantes aprenderem sobre HTTP, JSON e APIs.

## 🎯 Funcionalidades

- 🌡️ **Temperatura** - Mostra máximas e mínimas
- 💧 **Precipitação** - Informações sobre chuva
- 📅 **Previsão** - Próximos 5 dias
- 🎨 **Emojis** - Interface visual intuitiva

## 🚀 Como Usar

### Pré-requisitos
- .NET 8.0 ou superior
- Conexão com internet

### Executar o Projeto

```bash
dotnet run
```

## 💡 Conceitos Aprendidos

- **HTTP Requests** - Uso de `HttpClient`
- **JSON Parsing** - Trabalhar com `JsonDocument`
- **Async/Await** - Operações assíncronas
- **APIs REST** - Consumir dados de APIs
- **Tratamento de Exceções** - HttpRequestException
- **DateTime** - Manipulação de datas
- **Switch Expression** - Lógica condicional

## 📚 Estrutura do Código

```
Program.cs
├── Main() - Ponto de entrada
├── ObterClima() - Faz requisição à API
└── ExibirClima() - Formata e exibe dados
```

## 🎓 Ideal Para

- Aprender sobre HTTP e APIs
- Entender JSON e parsing
- Praticar async/await
- Consumir APIs públicas
- Projeto intermediário em portfólio

## 📝 Exemplo de Uso

```
╔════════════════════════════════════╗
║      APLICATIVO DE CLIMA          ║
╚════════════════════════════════════╝

Digite a cidade (ou pressione Enter para São Paulo): 

🔍 Buscando informações de clima para São Paulo...

╔════════════════════════════════════╗
║  PREVISÃO DE CLIMA - São Paulo    ║
╚════════════════════════════════════╝

📅 27/03/2026 Thu
   🌡️  Máx: 28.5°C | Min: 22.1°C
   ☀️ Chuva: 0.0mm

📅 28/03/2026 Fri
   🌡️  Máx: 27.2°C | Min: 21.5°C
   🌤️ Chuva: 1.2mm

...
```

## 🔗 API Utilizada

- **Open-Meteo** - API gratuita e sem autenticação
- Endpoint: `https://api.open-meteo.com/v1/forecast`
- Dados: Temperatura, precipitação, umidade, etc.

## 🔐 Características

- ✓ Sem necessidade de API key
- ✓ Requisição assíncrona
- ✓ Parsing robusto de JSON
- ✓ Tratamento de erros
- ✓ Emojis para melhor UX

## 🔄 Possíveis Melhorias

- Geocoding de cidades (converter nome em coordenadas)
- Salvar favorites
- Histórico de consultas
- Interface gráfica
- Integração com múltiplas APIs
- Cache de dados
- Notificações de alerta

---

**Autor:** Arthur Angelo De Jesus  
**Linguagem:** C#  
**Nível:** Intermediário ⭐⭐
