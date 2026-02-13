import { apiDelete } from "@/services/api/api_functions";

export default function deleteGameImage(
  gameId: string,
  imageUrl: string
): Promise<void> {
  return apiDelete<void>(
    `/Games/${gameId}/delete-image?imageUrl=${encodeURIComponent(imageUrl)}`
  );
}
