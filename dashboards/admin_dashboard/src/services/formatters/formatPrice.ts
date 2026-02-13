export default function formatPrice(price: number): string {
  const a = price / 100;
  return a.toFixed(2);
}
