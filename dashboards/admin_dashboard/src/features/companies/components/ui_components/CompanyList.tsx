import { useState } from "react";
import CompanyTile from "./CompanyTile";
import EditCompanyDialog from "./EditCompanyDialog";
import DeleteCompanyDialog from "./DeleteCompanyDialog";
import ManageCompanyAdminsDialog from "./ManageCompanyAdminsDialog";

import type { CompanyInformationWithLocations } from "../../types";

type CompanyListProps = {
  companies: CompanyInformationWithLocations[];
};

export default function CompanyList({ companies }: CompanyListProps) {
  const [editingCompanyId, setEditingCompanyId] = useState<string | null>(null);
  const [deletingCompanyId, setDeletingCompanyId] = useState<string | null>(
    null
  );
  const [manageCompanyAdminsCompanyId, setManageCompanyAdminsCompanyId] =
    useState<string | null>(null);

  const editingCompany =
    editingCompanyId != null
      ? companies.find((c) => c.id === editingCompanyId) ?? null
      : null;

  const deletingCompany =
    deletingCompanyId != null
      ? companies.find((c) => c.id === deletingCompanyId) ?? null
      : null;

  const managingCompanyAdmins =
    manageCompanyAdminsCompanyId != null
      ? companies.find((c) => c.id === manageCompanyAdminsCompanyId) ?? null
      : null;

  return (
    <>
      <div className="grid gap-6 sm:grid-cols-1 md:grid-cols-2 lg:grid-cols-2 xl:grid-cols-4">
        {companies.map((company) => (
          <CompanyTile
            key={company.id}
            info={company}
            onEdit={(c) => setEditingCompanyId(c.id)}
            onDelete={(c) => setDeletingCompanyId(c.id)}
            onManage={(c) => setManageCompanyAdminsCompanyId(c.id)}
          />
        ))}
      </div>

      <EditCompanyDialog
        open={!!editingCompany}
        info={editingCompany}
        onOpenChange={(open) => {
          if (!open) setEditingCompanyId(null);
        }}
      />

      <DeleteCompanyDialog
        open={!!deletingCompany}
        company={deletingCompany}
        onOpenChange={(open) => {
          if (!open) setDeletingCompanyId(null);
        }}
      />

      <ManageCompanyAdminsDialog
        open={!!managingCompanyAdmins}
        info={managingCompanyAdmins}
        onOpenChange={(open) => {
          if (!open) setManageCompanyAdminsCompanyId(null);
        }}
      />
    </>
  );
}
