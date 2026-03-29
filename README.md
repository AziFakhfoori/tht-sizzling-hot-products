<div id="top"></div>

<h1 align="center">
  <br> 
  <img src="readme/logo.png" width="800" alt="Bunnings Take Home Assignment" />
  <br>  <br>
  Sizzling Hot Products
  <br>
</h1>

<!-- TABLE OF CONTENTS -->
<details>
  <summary>Table of Contents</summary>
  <ol>
    <li>
      <a href="#brief">Brief</a>
    </li>
    <li><a href="#objective">Objective</a></li>
    <li><a href="#business-rules">Business Rules</a></li>
    <li><a href="#how-to-run-the-code">How to Run the Code</a></li>
    <li><a href="#how-to-run-the-unit-tests">How to Run the Unit Tests</a></li>
    <li><a href="#note-on-tooling">Note on Tooling</a></li>
    <li><a href="#assumptions">Assumptions</a></li>
    <li><a href="#expected-outcomes">Expected Outcomes</a></li>
     <li><a href="#extra-points">Extra points</a></li>
  </ol>
</details>

## 📖 Brief

Bunnings is launching a brand-new page on their website to allow customers to view

- A history of the top sizzling hot product for each day
- The top sizzling hot product over the past 3 days

<p align="right">(<a href="#top">back to top</a>)</p>

## 🎯 Objective

Implement a solution to calculate the sizzling hot products using the business rules defined below.

<p align="right">(<a href="#top">back to top</a>)</p>

## 🚦 Business Rules

1. A product sale should only be counted once per order.
   <br>
   > For example if an order contains a purchase of five hammers it should be counted as a one sale
   > towards the product sales total, not five.
   ```json
   [
     {
       "orderId": "O10",
       "customerId": "C1",
       "entries": [{ "id": "P1", "quantity": 2 }],
       "date": "19/07/2021",
       "status": "completed"
     }
   ]
   ```
2. Multiple orders of the same product by the same customer on the same day should be excluded from the product sales total.
   <br>

   > For example if a customer purchased the same product twice in one day in two separate orders, it should be counted as a one sale towards the product total, not two.

   ```json
   [
     {
       "orderId": "O10",
       "customerId": "C1",
       "entries": [{ "id": "P1", "quantity": 2 }],
       "date": "19/07/2021",
       "status": "completed"
     },
     {
       "orderId": "O11",
       "customerId": "C1",
       "entries": [{ "id": "P1", "quantity": 3 }],
       "date": "19/07/2021",
       "status": "completed"
     }
   ]
   ```

3. Cancelled orders should be credited against the product total.
   <br>

   > For example if a customer cancels an order today that was placed yesterday, that product sale should be removed from the product sales total for that day or period.

   ```json
   [
     {
       "orderId": "O10",
       "customerId": "C1",
       "entries": [...],
       "date": "19/07/2021",
       "status": "completed"
     }, {
       "orderId": "O11",
       "date": "20/07/2021",
       "status": "cancelled"
     }
   ]
   ```

4. In the case of product sales being equal for two or more products, sort the products alphabetically and select the first one in the list.
   <br>
   > For example If a "Hammer" and "BBQ" had similar sales you select "BBQ"

<p align="right">(<a href="#top">back to top</a>)</p>


## ⚙️ How to run the code

**Prequisites**: [.NET 10.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

Please use the provided scripts in terminal/PowerShell from the project `src/TheSizzlingHotProducts` to execute the code. The script will build and run the application with the required arguments to produce the expected outcomes. You can also add custom arguments as needed.

### macOS / Linux
Run `./run.sh` 

### Windows (PowerShell)
Run `./run.ps1`

### Manual in terminal
```
dotnet build
dotnet run -- 19/07/2021
dotnet run -- 20/07/2021
dotnet run -- 21/07/2021
dotnet run -- 19/07/2021 21/07/2021
```

<p align="right">(<a href="#top">back to top</a>)</p>

## ⚙️ How to run the unit tests

**Prequisites**: [.NET 10.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

Please use the provided scripts in terminal/PowerShell from the project `TheSizzlingHotProducts.Tests` to execute the unit tests. The script will build and run the unit tests and display coverage information in terminal.

### macOS / Linux
Run `./test.sh` 

### Windows (PowerShell)
Run `./test.ps1`

### Manual in terminal
```
// Run unit tests
dotnet test

// Run unit tests with test coverage
dotnet test /p:CollectCoverage=true
```

<p align="right">(<a href="#top">back to top</a>)</p>

## 🔨 Note on Tooling

AI tools were used to assist with unit test boilerplate and minor refactoring suggestions. 
All design decisions, core business logic, and final implementations were completed and reviewed by myself.


## 🔨 Assumptions

1. For calculations assume today's date is 21/07/2021.
2. For period calculations, assume the start and end dates are inclusive.
3. Cancelled orders are credited globally from the provided input data: if an order ID appears with status cancelled, the corresponding completed order is excluded from daily and period totals regardless of when the cancellation occurred.
4. Orders contain invalid date or customer ID or product ID are treated as invalid orders and excluded from calculations.
5. The solution is designed to support alternative strategies for sales calculation, top product selecting and data input for determining the top sizzling hot product.
6. Date arguments are validated in `dd/MM/yyyy` format. Invalid dates and reversed ranges are treated as invalid input.

<p align="right">(<a href="#top">back to top</a>)</p>

## 🎓 Expected Outcomes

Based on the inputs in this repo and using the business rules in the README the outcomes should be as follows:

<table>
  <tr>
    <td nowrap><strong>Date or Period</strong></td>
    <td nowrap><strong>Top Sizzling Hot Product</strong></td>
  </tr>
  <tr>
    <td nowrap>19/07/2021</td>
    <td>Ezy Storage 37L Flexi Laundry Basket - White</td>
  </tr>
 <tr>
    <td nowrap>20/07/2021</td>
    <td>Ezy Storage 37L Flexi Laundry Basket - White</td>
  </tr>
   <tr>
    <td nowrap>21/07/2021</td>
    <td>Arlec 160W Crystalline Solar Foldable Charging Kit</td>
  </tr>
    <tr>
    <td nowrap>19/07/2021 - 21/07/2021 </td>
    <td>Ezy Storage 37L Flexi Laundry Basket - White</td>
  </tr>
</table>

<p align="right">(<a href="#top">back to top</a>)</p>

## ✨ Extra points

1. Providing well unit-tested code.
2. Considering design patterns & S.O.L.I.D principles
3. Considering other inputs and edge cases outside the supplied ones.

<p align="right">(<a href="#top">back to top</a>)</p>
