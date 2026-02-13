export default function oreToKroneAndOre(totalOre: number): {
  krone: number;
  ore: number;
} {
  const krone = Math.floor(totalOre / 100);
  const ore = totalOre % 100;
  return { krone, ore };
}
