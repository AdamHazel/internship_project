import { apiDelete } from "@/services/api/api_functions";

export default function deletePricePlan(planId: string): Promise<void> {
  return apiDelete<void>(`/PricePlan/delete-price-plan/${planId}`);
}
