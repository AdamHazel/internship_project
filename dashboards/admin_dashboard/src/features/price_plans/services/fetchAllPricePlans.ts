import { apiGet } from "@/services/api/api_functions";
import type { SimplePricePlanInformation } from "@/features/price_plans/types";

export default function fetchAllPricePlans(): Promise<
  SimplePricePlanInformation[]
> {
  return apiGet<SimplePricePlanInformation[]>(
    "/PricePlan/fetch-all-basic-price-plans"
  );
}
