import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { locationOperatorService } from '@/services/API/locationOperatorApi';
import type {
  CreateLocationOperatorDto,
  UpdateLocationOperatorDto,
} from '@/types/locationOperator';

export const locationOperatorKeys = {
  all: ['locationOperators'] as const,
  lists: () => [...locationOperatorKeys.all, 'list'] as const,
  details: () => [...locationOperatorKeys.all, 'detail'] as const,
  detail: (id: string) => [...locationOperatorKeys.details(), id] as const,
};

export function useLocationOperators() {
  return useQuery({
    queryKey: locationOperatorKeys.lists(),
    queryFn: locationOperatorService.getLocationOperators,
  });
}

export function useLocationOperator(id: string | undefined) {
  return useQuery({
    queryKey: locationOperatorKeys.detail(id!),
    queryFn: () => locationOperatorService.getLocationOperatorById(id!),
    enabled: !!id,
  });
}

export function useCreateLocationOperator() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (dto: CreateLocationOperatorDto) =>
      locationOperatorService.createLocationOperator(dto),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: locationOperatorKeys.lists() });
    },
  });
}

export function useUpdateLocationOperator() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (dto: UpdateLocationOperatorDto) =>
      locationOperatorService.updateLocationOperator(dto),
    onSuccess: (_, variables) => {
      queryClient.invalidateQueries({ queryKey: locationOperatorKeys.lists() });
      queryClient.invalidateQueries({
        queryKey: locationOperatorKeys.detail(variables.id),
      });
    },
  });
}

export function useDeleteLocationOperator() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => locationOperatorService.deleteLocationOperator(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: locationOperatorKeys.lists() });
    },
  });
}
