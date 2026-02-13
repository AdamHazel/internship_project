import DeleteConnectedAdminButton from "./DeleteConnectedAdminButton";
import type { ConnectedAdmin } from "../../types";

type ConnectedAdminsViewerProps = {
  admins: ConnectedAdmin[];
  companyId: string;
};

export default function ConnectedAdminsViewer({
  admins,
  companyId,
}: ConnectedAdminsViewerProps) {
  return (
    <div>
      {admins.map((admin) => (
        <div
          key={admin.userId}
          className="p-4 border rounded mb-2 flex items-center justify-between"
        >
          <div>
            <h4 className="font-semibold">{admin?.name}</h4>
            <p className="text-sm text-gray-600">{admin?.email}</p>
          </div>

          <DeleteConnectedAdminButton
            companyId={companyId}
            userId={admin.userId}
          />
        </div>
      ))}
    </div>
  );
}
