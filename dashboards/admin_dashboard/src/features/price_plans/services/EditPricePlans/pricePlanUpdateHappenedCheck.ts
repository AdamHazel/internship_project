import type { EditPricePlanFormData } from "../../types";

function pricePlanUpdateHappenedCheck(
  initialPlanData: EditPricePlanFormData,
  updatedPlanData: EditPricePlanFormData
): boolean {
  if (initialPlanData.name !== updatedPlanData.name) {
    return true;
  }
  if (initialPlanData.priceKr !== updatedPlanData.priceKr) {
    return true;
  }
  if (initialPlanData.priceOre !== updatedPlanData.priceOre) {
    return true;
  }
  if (initialPlanData.description !== updatedPlanData.description) {
    return true;
  }
  return false;
}

export default pricePlanUpdateHappenedCheck;
