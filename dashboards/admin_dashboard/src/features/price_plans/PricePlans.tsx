import { useState, useEffect } from "react";
import useFetchPricePlans from "./hooks/useFetchPricePlans";

import AddPricePlanButton from "./components/AddPricePlan/AddPricePlanButton";
import PricePlanList from "@/features/price_plans/components/ui_components/PricePlanList";
import PageHeader from "@/components/header/PageHeader";
import GeneralSearchbar from "@/components/searchbar/GeneralSearchbar";
import { Spinner } from "@/components/ui/spinner";
import { showErrorToast } from "@/services/toaster/toaster_functions";

import type { SimplePricePlanInformation } from "@/features/price_plans/types";
import type { AxiosError } from "axios";

export default function PricePlansScreen() {
  const { data, isLoading, isError, error, isFetching } = useFetchPricePlans();
  const [searchQuery, setSearchQuery] = useState<string>("");

  useEffect(() => {
    if (isError && error && !isFetching) {
      const axiosError = error as AxiosError;
      showErrorToast(
        `${axiosError.response?.data}`,
        axiosError.response?.status
      );
    }
  }, [isError, error, isFetching]);

  const filteredPlans: SimplePricePlanInformation[] = data
    ? [...data]
        .filter((plan) =>
          plan.pricePlanName.toLowerCase().startsWith(searchQuery.toLowerCase())
        )
        .sort((a, b) =>
          new Intl.Collator().compare(a.pricePlanName, b.pricePlanName)
        )
    : [];

  return (
    <div>
      <PageHeader title="Price Plans" />
      {isLoading || isError ? (
        <div className="flex flex-row text-muted-foreground">
          <span className="">Loading price plans...</span>
          <Spinner className="ml-4 size-6" />
        </div>
      ) : (
        <div className="space-y-6 mt-4">
          <div className="flex w-full space-x-4">
            <div className="grow">
              <GeneralSearchbar
                query={searchQuery}
                setSearchQuery={setSearchQuery}
                placeholder="Search price plans..."
              />
            </div>
            <AddPricePlanButton />
          </div>

          {filteredPlans.length > 0 ? (
            <PricePlanList plans={filteredPlans} />
          ) : (
            <p className="text-muted-foreground">No price plans found.</p>
          )}
        </div>
      )}
    </div>
  );
}
