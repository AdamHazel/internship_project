import { useQuery } from "@tanstack/react-query";
import fetchAllGames from "../services/fetchAllGames";

export default function useFetchGames() {
  return useQuery({
    queryKey: ["games"],
    queryFn: fetchAllGames,
    retry: false,
    staleTime: 1 * 30 * 1000, // 30 seconds
    refetchOnMount: true,
  });
}
