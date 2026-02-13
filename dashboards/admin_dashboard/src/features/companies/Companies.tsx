import PageHeader from "@/components/header/PageHeader";
import useFetchCompanies from "./hooks/useFetchCompanies";
import GeneralSearchbar from "@/components/searchbar/GeneralSearchbar";
import CompanyList from "./components/ui_components/CompanyList";
import AddCompanyButton from "./components/AddCompanies/AddCompanyButton";

import { showErrorToast } from "@/services/toaster/toaster_functions";
import { Spinner } from "@/components/ui/spinner";

import { useState, useEffect } from "react";

import type { CompanyInformationWithLocations } from "./types";
import type { AxiosError } from "axios";

export default function CompaniesScreen() {
  const { data, isLoading, isError, error, isFetching } = useFetchCompanies();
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

  const filteredCompanies: CompanyInformationWithLocations[] = data
    ? [...data]
        .filter((company) =>
          company.name.toLowerCase().startsWith(searchQuery.toLowerCase())
        )
        ?.sort((a, b) => new Intl.Collator().compare(a.name, b.name))
    : [];

  return (
    <div>
      <PageHeader
        title="Companies"
        subtitle="Manage connected companies here."
      />
      {isLoading || isError ? (
        <div className="flex flex-row text-muted-foreground">
          <span className="">Loading companies...</span>
          <Spinner />
        </div>
      ) : (
        <div className="space-y-6 mt-4">
          <div className="flex w-full space-x-4">
            <div className="grow">
              <GeneralSearchbar
                query={searchQuery}
                setSearchQuery={setSearchQuery}
                placeholder="Search games"
              />
            </div>
            <AddCompanyButton />
          </div>

          {filteredCompanies.length > 0 ? (
            <>
              <CompanyList companies={filteredCompanies} />
            </>
          ) : (
            <p className="text-muted-foreground">No companies found.</p>
          )}
        </div>
      )}
    </div>
  );
}
