import { useQuery } from "@tanstack/react-query";
import fetchAllPricePlans from "../services/fetchAllPricePlans";

export default function useFetchPricePlans() {
  return useQuery({
    queryKey: ["pricePlans"],
    queryFn: fetchAllPricePlans,
    retry: false,
    staleTime: 1 * 30 * 1000, // 30 seconds
    refetchOnMount: true,
  });
}
