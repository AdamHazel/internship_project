import { useQuery } from "@tanstack/react-query";
import fetchAllCompanies from "../services/fetchAllCompanies";

export default function useFetchCompanies() {
  return useQuery({
    queryKey: ["companies"],
    queryFn: fetchAllCompanies,
    retry: false,
    staleTime: 1 * 30 * 1000, // 30 seconds
    refetchOnMount: true,
  });
}
