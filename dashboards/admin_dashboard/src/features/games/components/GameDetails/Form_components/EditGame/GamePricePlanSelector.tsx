import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { useState, useEffect, useMemo } from "react";

import { showErrorToast } from "@/services/toaster/toaster_functions";
import formatPrice from "@/services/formatters/formatPrice";

import useFetchPricePlans from "@/features/price_plans/hooks/useFetchPricePlans";
import type { SimplePricePlanInformation } from "@/features/price_plans/types";
import type { AxiosError } from "axios";

type GamePricePlanSelectorProps = {
  id: string;
  name: string;
  defaultPlan: SimplePricePlanInformation;
};

export default function GamePricePlanSelector({
  id,
  name,
  defaultPlan,
}: GamePricePlanSelectorProps) {
  const { data, isLoading, isError, error, isFetching } = useFetchPricePlans();
  const [value, setValue] = useState<string>(defaultPlan.id);

  useEffect(() => {
    setValue(defaultPlan.id);
  }, [defaultPlan.id]);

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
    if (!data || isLoading || isError) {
      return [defaultPlan];
    }

    const merged = [...data];

    if (!merged.some((plan) => plan.id === defaultPlan.id)) {
      merged.push(defaultPlan);
    }

    const collator = new Intl.Collator();
    merged.sort((a, b) => collator.compare(a.pricePlanName, b.pricePlanName));

    return merged;
  }, [data, isLoading, isError, defaultPlan]);

  return (
    <>
      <input type="hidden" name={name} value={value} />
      <Select value={value} onValueChange={setValue}>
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
