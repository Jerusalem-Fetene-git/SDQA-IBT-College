<!DOCTYPE HTML>

<html>

<head>
  <title>Untitled</title>
</head>

<body>
<!-- Creating web forms -->
<fieldset>
<legend> Login</legend>
<form>
    <label for="name">Name:</label> <input type="text" placeholder="enter your name" required min="10" maxlength="50" />
    <br> <br>
    <label for="password">Password:</label> <input type="password" required min="5" maxlength="20" pattern="A-Za-z{5}[0-9]{6}" />
    <br><br>
    <input type="submit" style="float:flex;"/>
</form>
</fieldset>


    <script>
    let myname=name=>`Welcome, ${name}`;
    myname("Jerusalem");
    // Callbacks: passing a function in
    // "do something to each item"
function forEachPrice(prices, action) {
for (const p of prices) {
action(p); // call what we got
}
}
forEachPrice([120, 200, 160], price => {
document.write(`<br>${price} ETB`);
});

         // Returning a function: factories
// build a custom discounter
function discountBy(percent) {
return price => price * (1 - percent);
}
const member = discountBy(0.10); // 10%
const sale = discountBy(0.25); // 25%
document.write("<br>//Returning a function: factories <br>");
document.write(member(1000)); // 900
document.write("<br><br>");
document.write(sale(1000)); // 750

            // composing function
  // small, single-purpose pieces
const addVat = n => n * 1.15;
const addService = n => n + 30;
const toETB = n => `${n.toFixed(2)} ETB`;
// run them in sequence
const pipe = (...fns) => x =>
fns.reduce((acc, fn) => fn(acc), x);
const checkout = pipe(addVat, addService, toETB);
document.write("<br><br>");
document.write(checkout(480)); // "582.00 ETB"



// Day18: material code snippets

//Creating & accessing arrays
const menu = ['Doro Wat', 'Tibs', 'Shiro'];
menu[0]; // "Doro Wat" (zero-based)
menu.length; // 3
menu[menu.length - 1]; // last item
menu.push("Firfir"); // add to end
menu.pop(); // remove from end
menu.includes("Tibs"); // true
menu.indexOf("Shiro"); // 2

// map — transform every item
const prices = [120, 200, 160]; // ETB
// add 15% VAT to each — returns a NEW array
const withVat = prices.map(p => p * 1.15);
// [138, 230, 184]
// build labels for the screen
const labels = menu.map(d => ` ${d}`);


// filter & find — select items
const dishes = [
{ name: "Tibs", price: 200, veg: false },
{ name: "Shiro", price: 120, veg: true },
{ name: "Misir", price: 110, veg: true },
];
// keep items where the test is true
dishes.filter(d => d.veg); // 2 items
dishes.filter(d => d.price < 150);
// first match only
dishes.find(d => d.name === "Shiro");

// reduce & chaining
const prices = [120, 200, 160];
// fold a list into ONE value
const total = prices.reduce(
(sum, p) => sum + p, 0); // 480


// methods return arrays → chain them
dishes
.filter(d => d.veg)
.map(d => d.price)
.reduce((s, p) => s + p, 0); // 230


// Object basics

const customer = {
name: "Almaz Bekele",
phone: "+251911234567",
city: "Addis Ababa",
member: true,
};
customer.name; // dot access
customer["phone"]; // bracket access
customer.member = false; // update
customer.email = "a@x.et"; // add key


// Methods & this

const account = {
owner: "Dawit",
balance: 5000, // ETB
deposit(amount) {
this.balance += amount;
return this.balance;
},
};
account.deposit(1500); // 6500
//Nested data: arrays of objects


const order = {
id: 1042,
customer: "Tigist Mengistu",
items: [
{ name: "Tibs", qty: 2, price: 200 },
{ name: "Shiro", qty: 1, price: 120 },
],
};
order.items[0].name; // "Tibs"
order.items.length; // 2
order.items
.reduce((s, i) => s + i.qty * i.price, 0);
// 520 ETB

// Looping over objects

const prices = { tibs: 200, shiro: 120 };
// keys
for (const dish of Object.keys(prices)) {
console.log(dish);
}
// key AND value together
for (const [dish, price] of
Object.entries(prices)) {
console.log(`${dish}: ${price} ETB`);
}

//Destructuring objects & arrays

const user = { name: "Hanna", city: "Bole" };
// pull keys into variables by name
const { name, city } = user;
name; // "Hanna" city; // "Bole"
// rename + default
const { name: who, member = false } = user;
// arrays destructure by POSITION
const [first, second] = ["Tibs", "Shiro"];


// The spread operator

// copy an array (not a reference)
const menu = ["Tibs", "Shiro"];
const copy = [...menu];
// merge arrays
const full = [...menu, "Firfir", "Buna"];
// copy + override object keys
const user = { name: "Eyob", city: "Piassa" };
const updated = { ...user, city: "Kazanchis" };


// Rest — gather the leftovers

// rest in array destructuring
const [winner, ...others] =
["Almaz", "Dawit", "Hanna"];
winner; // "Almaz"
others; // ["Dawit", "Hanna"]
// rest in object destructuring
const { id, ...rest } = order;
// id pulled out, rest = everything else

// Safe access: ?. and ??
const order = { customer: { name: "Sami" } };
// optional chaining — stop if missing
order.customer?.name; // "Sami"
order.payment?.method; // undefined
// ^ no crash, even though payment missing
// nullish coalescing — default only if
// null/undefined (NOT 0 or "")
const fee = order.fee ?? 60;

// module export & import
// named exports
export const VAT = 0.15;
export const withVat = n => n * (1 + VAT);
// default export (one per file)
export default function format(n) {
return `${n.toFixed(2)} ETB`;
}
//
import format, { withVat, VAT }
from "./pricing.js";
format(withVat(480)); // "552.00 ETB"

/* Modules in the browser & beyond
//<script type="module" src="app.js">
//</script>   */

//<!-- type="module" enables import -->
//Putting it together — a data pipeline

const orders = [
{ id: 1, items: [{ p: 200, q: 2 }], vip: true },
{ id: 2, items: [{ p: 120, q: 1 }], vip: false },
];
const total = ({ items }) => // destructure
items.reduce((s, { p, q }) => s + p * q, 0);
const report = orders
.filter(o => o.vip) // select
.map(o => ({ ...o, total: total(o) })) // add
.map(o => `#${o.id}: ${o.total} ETB`); // label
// ["#1: 400 ETB"]
    </script>
</body>

</html>