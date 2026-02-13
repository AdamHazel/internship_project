import { useState, useEffect } from "react";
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
import { mockLocationAdmins, type LocationAdmin } from "@/mockingfiles/locationAdminMocks";
import { mockLocations, type Location } from "@/mockingfiles/locationMocks";
import { toast } from "sonner";
import { LocationAdminDialog } from "@/components/dialogs/LocationAdmin/LocationAdminDialog";
import { locationAdminService } from "@/services/API/locationAdminApi";

// CompanyAdmin and LocationAdmin can create/manage location admins
// Soft delete = activate/deactivate (isActive flag)
export function LocationAdminsPage() {
  const { user } = useAuth();
  
  // Role-based access control
  const isCompanyAdmin = user?.role === UserRole.CompanyAdmin;
  const isLocationAdmin = user?.role === UserRole.LocationAdmin;

  // Dialog state - unified for create/edit/view
  type DialogMode = "create" | "edit" | "view";
  const [dialogOpen, setDialogOpen] = useState(false);
  const [dialogMode, setDialogMode] = useState<DialogMode>("create");
  const [selectedAdmin, setSelectedAdmin] = useState<LocationAdmin | null>(null);
  
  const [locations, setLocations] = useState<Location[]>([]);

  // Using mock data for now /^-^\
  // use tanstack query like this:
  // See: https://tanstack.com/query/v4/docs/react/guides/queries
  
  /*
  const { status, data: locationAdmins } = useQuery({
  queryKey: ['locationAdmins'],
  queryFn: locationAdminService.getLocationAdmins,});
  const isLoadingAdmins = status === 'loading';
   */

  const [locationAdmins, setLocationAdmins] = useState<LocationAdmin[]>(
    mockLocationAdmins.filter((admin) => admin.companyId === (user?.companyId || "comp-1"))
  );

  useEffect(() => {
    // Load locations for the company
    const companyLocations = mockLocations.filter(
      (loc) => loc.companyId === (user?.companyId || "comp-1")
    );
    setLocations(companyLocations);
  }, [user?.companyId]);

  /* Handle toggle for soft delete - activate/deactivate admin
   * Does not permanently delete, just sets isActive flag
   */
  const handleToggleActive = async (admin: LocationAdmin) => {
    try {
      // Call API to update admin status
      await locationAdminService.updateLocationAdmin({
        id: admin.id,
        isActive: !admin.isActive
      });
      
      // Update local state
      setLocationAdmins(prev => 
        prev.map(a => 
          a.id === admin.id 
            ? { ...a, isActive: !a.isActive }
            : a
        )
      );
      
      toast.dismiss();
      toast.success(
        admin.isActive 
          ? "Location admin deactivated" 
          : "Location admin activated"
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
  const handleViewDetails = (admin: LocationAdmin) => {
    setSelectedAdmin(admin);
    setDialogMode("view");
    setDialogOpen(true);
  };

  // Open edit dialog
  const handleEdit = (admin: LocationAdmin) => {
    // Split FullName into firstName and lastName
    const nameParts = admin.name.split(' ');
    const lastName = nameParts.pop() || '';
    const firstName = nameParts.join(' ') || '';
    
    setSelectedAdmin({
      ...admin,
      // Add firstName/lastName to defaultValues for dialog
      name: admin.name,
    });
    setDialogMode("edit");
    setDialogOpen(true);
  };

  // Handle dialog success (create/edit)
  const handleDialogSuccess = (adminId: string) => {
    // Reload admins list
    const companyAdmins = mockLocationAdmins.filter(
      (admin) => admin.companyId === (user?.companyId || "comp-1")
    );
    setLocationAdmins(companyAdmins);
    
    toast.success(
      dialogMode === "create" 
        ? "Location admin created successfully!" 
        : "Location admin updated successfully!"
    );
  };

  // Prepare defaultValues for dialog /)´ᵕ`(\っ
  const getDialogDefaultValues = () => {
    if (!selectedAdmin || dialogMode === "create") return undefined;
    
    // Split FullName for edit mode ⊂/)´ᵕ`(\
    const nameParts = selectedAdmin.name.split(' ');
    const lastName = nameParts.pop() || '';
    const firstName = nameParts.join(' ') || '';
    
    return { // ⊂/)´ᵕ`(\っ
      id: selectedAdmin.id,
      firstName,
      lastName,
      email: selectedAdmin.email,
      locationId: selectedAdmin.locationId || undefined,
    };
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-3xl font-bold mb-2">Location Admins</h1>
          <p className="text-muted-foreground">
            {isCompanyAdmin 
              ? "Manage location administrators for your company"
              : "Manage administrators for your locations"}
          </p>
        </div>
        <Button onClick={handleOpenCreate}>
          <Plus className="mr-2 h-4 w-4" />
          Add Location Admin
        </Button>
      </div>

      <div className="rounded-lg border bg-card">
        {locationAdmins.length === 0 ? (
          <div className="p-6">
            <p className="text-sm text-muted-foreground">
              No location admins, yet.
            </p>
          </div>
        ) : (
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Name</TableHead>
                <TableHead>Email</TableHead>
                <TableHead>Location</TableHead>
                <TableHead>Status</TableHead>
                <TableHead className="text-right">Actions</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {locationAdmins.map((admin) => (
                <TableRow key={admin.id}>
                  <TableCell className="font-medium">{admin.name}</TableCell>
                  <TableCell>{admin.email}</TableCell>
                  <TableCell>
                    {admin.locationName || (admin.locationId ? "Assigned" : "Not assigned")}
                  </TableCell>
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

      {/* Unified LocationAdmin Dialog */}
      <LocationAdminDialog
        open={dialogOpen}
        onOpenChange={setDialogOpen}
        mode={dialogMode}
        companyId={user?.companyId || "comp-1"}
        locations={locations}
        defaultValues={getDialogDefaultValues()}
        onSuccess={handleDialogSuccess}
      />
    </div>
  );
}