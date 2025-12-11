# Conversor de Moedas CLI em C#

Este é um projeto simples de um conversor de moedas que roda diretamente na linha de comando (CLI), desenvolvido em C#. O objetivo é demonstrar os fundamentos da linguagem, como manipulação de tipos de dados, validação de entrada, estruturas de controle e o uso de coleções.

## 🚀 Funcionalidades

* **Conversão entre Múltiplas Moedas**: Permite ao usuário escolher uma moeda de origem e uma de destino a partir de uma lista pré-definida.
* **Taxas de Câmbio Fixas**: Utiliza um conjunto de taxas de câmbio pré-definidas no código para realizar os cálculos.
* **Validação de Entrada**:
    * Verifica se o valor a ser convertido é um número válido e positivo.
    * Verifica se os códigos das moedas de origem e destino são válidos.
* **Interface Interativa**: Permite que o usuário realize múltiplas conversões em uma única execução do programa.

## 🛠️ Tecnologias Utilizadas

* **C#**: Linguagem de programação principal.
* **.NET**: Plataforma de desenvolvimento.
* **VS Code**: Editor de código utilizado para o desenvolvimento.

## ⚙️ Como Executar

Você precisará ter o [.NET SDK](https://dotnet.microsoft.com/download) instalado em sua máquina.

1.  **Clone o repositório:**
    ```bash
    git clone [https://github.com/seu-usuario/seu-repositorio.git](https://github.com/seu-usuario/seu-repositorio.git)
    ```
2.  **Navegue até o diretório do projeto:**
    ```bash
    cd seu-repositorio
    ```
3.  **Execute o programa:**
    O comando `dotnet run` irá compilar e iniciar a aplicação no seu terminal.
    ```bash
    dotnet run
    ```

## 🎮 Exemplo de Uso

```
=====================================
    Conversor de Moedas CLI em C#
=====================================
Autor: Ricardo Fiorini Cuato

Moedas disponíveis:
USD BRL EUR JPY GBP CAD

Digite a moeda de ORIGEM (ex: BRL): brl
Digite a moeda de DESTINO (ex: EUR): eur
Digite o valor em BRL a ser convertido: 100

--- Resultado ---
100,00 BRL equivalem a 17,52 EUR
-----------------

Deseja realizar outra conversão? (S/N): n

Obrigado por usar o conversor!
```

---
**Desenvolvido por Ricardo Fiorini Cuato**