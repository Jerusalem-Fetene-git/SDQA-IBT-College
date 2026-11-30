
    // modeule import and export in the modern JS
    // name exports
    export const vat=0.15;
    export const withVat=n=>n*(1+vat);
    // default export
    export default function format(n){
        return `${n.toFixed(2)} ETB`;
}
console.log(20);
// asyn await
async function getData(){
    const respon= await fetch("https://jsonplaceholder.typicode.com/users");
    const data= await respon.json();
    //console.log(data);
    console.log(data[5]);
}
getData();