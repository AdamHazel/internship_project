import { useQuery } from "@tanstack/react-query";
import fetchAllCompanyAdmins from "../services/fetchAllCompanyAdmins";

export default function useFetchCompanyAdmins() {
  return useQuery({
    queryKey: ["companyAdmins"],
    queryFn: fetchAllCompanyAdmins,
    retry: false,
    staleTime: 1 * 30 * 1000, // 30 seconds
    refetchOnMount: true,
  });
}
