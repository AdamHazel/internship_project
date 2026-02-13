import { apiPost } from "@/services/api/api_functions";
import type { EditPricePlanFormData } from "@/features/price_plans/types";

export default function updatePricePlan(
  updatedPlanData: EditPricePlanFormData
): Promise<void> {
  return apiPost<void>("/PricePlan/update-price-plan", updatedPlanData);
}
