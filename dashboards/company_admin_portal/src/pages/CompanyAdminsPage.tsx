import { useState } from "react";
import { Button } from "@/components/ui/button";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { Plus, Power } from "lucide-react";
import { useAuth } from "@/context/AuthContext";
import { UserRole } from "@/types/auth";
import { mockCompanyAdmins, type CompanyAdmin } from "@/mockingfiles/companyAdminMocks";
import { toast } from "sonner";
import { CompanyAdminDialog } from "@/components/dialogs/CompanyAdmin/CompanyAdminDialog";
import { companyAdminService } from "@/services/API/companyAdminApi";

export function CompanyAdminsPage() {
  const { user } = useAuth();
  const isNewbringerAdmin = user?.role === UserRole.NewbringerAdmin;

  // Dialog state - unified for create/edit/view
  type DialogMode = "create" | "edit" | "view";
  const [dialogOpen, setDialogOpen] = useState(false);
  const [dialogMode, setDialogMode] = useState<DialogMode>("create");
  const [selectedAdmin, setSelectedAdmin] = useState<CompanyAdmin | null>(null);

  /*
   * Filter admins based on user role:
   * - NewbringerAdmin: sees ALL company admins across all companies
   * - CompanyAdmin: only sees admins from their own company
   */
  const [companyAdmins, setCompanyAdmins] = useState<CompanyAdmin[]>(() => {
    if (isNewbringerAdmin) {
      return mockCompanyAdmins;
    }
    // CompanyAdmin only sees admins from their company
    return mockCompanyAdmins.filter(
      (admin) => admin.companyId === (user?.companyId || "comp-1")
    );
  });

  /*
   * Handle toggle for soft delete - activate/deactivate admin
   * Does not permanently delete, just sets isActive flag
   */
  const handleToggleActive = async (admin: CompanyAdmin) => {
    try {
      // Call API to update admin status
      await companyAdminService.updateCompanyAdmin({
        id: admin.id,
        isActive: !admin.isActive
      });
      
      // Update local state
      setCompanyAdmins(prev => 
        prev.map(a => 
          a.id === admin.id 
            ? { ...a, isActive: !a.isActive }
            : a
        )
      );
      
      toast.dismiss();
      toast.success(
        admin.isActive 
          ? "Company admin deactivated" 
          : "Company admin activated"
      );
    } catch (error) {
      console.error("Failed to toggle admin status:", error);
      toast.dismiss();
      toast.error("Failed to update admin status");
    }
  };

  // Open create dialog
  const handleOpenCreate = () => {
    setSelectedAdmin(null);
    setDialogMode("create");
    setDialogOpen(true);
  };

  // Open view details dialog
  const handleViewDetails = (admin: CompanyAdmin) => {
    setSelectedAdmin(admin);
    setDialogMode("view");
    setDialogOpen(true);
  };

  // Open edit dialog
  const handleEdit = (admin: CompanyAdmin) => {
    setSelectedAdmin(admin);
    setDialogMode("edit");
    setDialogOpen(true);
  };

  // Handle dialog success (create/edit)
  const handleDialogSuccess = () => {
    // Reload admins list
    const updatedAdmins = isNewbringerAdmin
      ? mockCompanyAdmins
      : mockCompanyAdmins.filter((admin) => admin.companyId === (user?.companyId || "comp-1"));
    
    setCompanyAdmins(updatedAdmins);
    
    toast.success(
      dialogMode === "create" 
        ? "Company admin created successfully!" 
        : "Company admin updated successfully!"
    );
  };

  // Prepare defaultValues for dialog
  const getDialogDefaultValues = () => {
    if (!selectedAdmin || dialogMode === "create") return undefined;
    
    // Split FullName for edit mode
    const nameParts = selectedAdmin.name.split(' ');
    const lastName = nameParts.pop() || '';
    const firstName = nameParts.join(' ') || '';
    
    return {
      id: selectedAdmin.id,
      firstName,
      lastName,
      email: selectedAdmin.email,
    };
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-3xl font-bold mb-2">Company Admins</h1>
          <p className="text-muted-foreground">
            {isNewbringerAdmin 
              ? "Manage company administrators across all companies"
              : "Manage administrators for your company"}
          </p>
        </div>
        <Button onClick={handleOpenCreate}>
          <Plus className="mr-2 h-4 w-4" />
          Add Company Admin
        </Button>
      </div>

      <div className="rounded-lg border bg-card">
        {companyAdmins.length === 0 ? (
          <div className="p-6">
            <p className="text-sm text-muted-foreground">
              No company admins yet.
            </p>
          </div>
        ) : (
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Name</TableHead>
                <TableHead>Email</TableHead>
                <TableHead>Status</TableHead>
                <TableHead className="text-right">Actions</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {companyAdmins.map((admin) => (
                <TableRow key={admin.id}>
                  <TableCell className="font-medium">{admin.name}</TableCell>
                  <TableCell>{admin.email}</TableCell>
                  <TableCell>
                    <span className={`text-xs px-2 py-0.5 rounded ${admin.isActive ? 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200' : 'bg-gray-100 text-gray-800 dark:bg-gray-800 dark:text-gray-200'}`}>
                      {admin.isActive ? "Active" : "Inactive"}
                    </span>
                  </TableCell>
                  <TableCell className="text-right">
                    <div className="flex items-center justify-end gap-2">
                      <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => handleToggleActive(admin)}
                        className="p-2"
                        aria-label={admin.isActive ? "Deactivate admin" : "Activate admin"}
                      >
                        <Power 
                          className={`h-5 w-5 transition-colors ${
                            admin.isActive 
                              ? "text-green-600 hover:text-green-700 dark:text-green-500" 
                              : "text-red-600 hover:text-red-700 dark:text-red-500"
                          }`}
                        />
                      </Button>
                      <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => handleEdit(admin)}
                      >
                        Edit
                      </Button>
                      <Button 
                        variant="ghost" 
                        size="sm"
                        onClick={() => handleViewDetails(admin)}
                      >
                        View
                      </Button>
                    </div>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        )}
      </div>

      {/* Unified CompanyAdmin Dialog */}
      <CompanyAdminDialog
        open={dialogOpen}
        onOpenChange={setDialogOpen}
        mode={dialogMode}
        companyId={user?.companyId || "comp-1"}
        defaultValues={getDialogDefaultValues()}
        onSuccess={handleDialogSuccess}
      />
    </div>
  );
}
