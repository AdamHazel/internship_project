import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { useEffect, useMemo } from "react";

import { showErrorToast } from "@/services/toaster/toaster_functions";
import formatPrice from "@/services/formatters/formatPrice";

import useFetchPricePlans from "@/features/price_plans/hooks/useFetchPricePlans";
import type { SimplePricePlanInformation } from "@/features/price_plans/types";
import type { AxiosError } from "axios";

type GamePricePlanSelectorWithoutDefaultPlanProps = {
  id: string;
  name: string;
  value: string;
  onChange: (value: string) => void;
};

export default function GamePricePlanSelectorWithoutDefaultPlan({
  id,
  name,
  value,
  onChange,
}: GamePricePlanSelectorWithoutDefaultPlanProps) {
  const { data, isError, error, isFetching } = useFetchPricePlans();

  useEffect(() => {
    if (isError && error && !isFetching) {
      const axiosError = error as AxiosError;
      showErrorToast(
        `${axiosError.response?.data}`,
        axiosError.response?.status
      );
    }
  }, [isError, error, isFetching]);

  const pricePlansOptions: SimplePricePlanInformation[] = useMemo(() => {
    const merged = [...(data || [])];

    const collator = new Intl.Collator();
    merged.sort((a, b) => collator.compare(a.pricePlanName, b.pricePlanName));

    return merged;
  }, [data]);

  return (
    <>
      <input type="hidden" name={name} value={value} required />
      <Select value={value} onValueChange={(val) => onChange(val)}>
        <SelectTrigger id={id} className="w-full">
          <SelectValue placeholder="Select price plan" />
        </SelectTrigger>
        <SelectContent>
          {pricePlansOptions.map((plan) => (
            <SelectItem key={plan.id} value={plan.id}>
              {plan.pricePlanName} ({formatPrice(plan.priceOre)} kr)
            </SelectItem>
          ))}
        </SelectContent>
      </Select>
    </>
  );
}
