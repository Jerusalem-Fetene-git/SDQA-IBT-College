import menuData from "../data/menu.json";
import specialsData from "../data/specials.json";

export async function fetchDishes() {
    return new Promise((resolve) => {
        setTimeout(() => {
            resolve(menuData.data);
        }, 400);
    });
}

export async function fetchSpecials() {
    return new Promise((resolve) => {
        setTimeout(() => {
            resolve(specialsData.data);
        }, 300);
    });
}