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
import { mockLocations, type Location } from "@/mockingfiles/locationMocks";
import { mockLocationAdmins } from "@/mockingfiles/locationAdminMocks";
import { toast } from "sonner";
import { LocationDialog } from "@/components/dialogs/Location/LocationDialog";
import { LocationAdminDialog } from "@/components/dialogs/LocationAdmin/LocationAdminDialog";
import { useDialogStore } from "@/stores/useDialogStore";
import { locationService } from "@/services/API/locationApi";

// CompanyAdmin can create/manage all locations for their company
export function LocationsPage() {
  const { user } = useAuth();
  
  // Role-based access control
  const isCompanyAdmin = user?.role === UserRole.CompanyAdmin;
  
  // Dialog state - unified for create/edit/view
  type DialogMode = "create" | "edit" | "view";
  const [locationDialogOpen, setLocationDialogOpen] = useState(false);
  const [locationDialogMode, setLocationDialogMode] = useState<DialogMode>("create");
  const [selectedLocation, setSelectedLocation] = useState<Location | null>(null);

  // LocationAdmin dialog state from Zustand
  const {
    isLocationAdminDialogOpen,
    closeLocationAdminDialog,
  } = useDialogStore();

  // Using mock data for now /^-^\
  // use tanstack query like this:
  // See: https://tanstack.com/query/v4/docs/react/guides/queries
  
  /*
  const { status, data: locations } = useQuery({
    queryKey: ['locations'],
    queryFn: locationService.getLocations,
  });
  const isLoadingLocations = status === 'loading';
  */

  const [locations, setLocations] = useState<Location[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  // Load locations from backend on mount
  useEffect(() => {
    const loadLocations = async () => {
      try {
        setIsLoading(true);
        const data = await locationService.getLocations();
        // Filter by company if user has companyId
        const filtered = user?.companyId 
          ? data.filter(loc => loc.companyId === user.companyId)
          : data;
        setLocations(filtered);
      } catch (error) {
        console.error("Failed to load locations:", error);
        toast.error("Could not load locations from server");
        setLocations([]);
      } finally {
        setIsLoading(false);
      }
    };
    
    loadLocations();
  }, [user?.companyId]);

  // Get available admins for the dropdown
  const availableAdmins = mockLocationAdmins.filter(
    (admin) => admin.companyId === (user?.companyId || "00000000-0000-0000-0000-000000000001")
  );

  // Open create dialog
  const handleOpenCreate = () => {
    setSelectedLocation(null);
    setLocationDialogMode("create");
    setLocationDialogOpen(true);
  };

  // Open view details dialog
  const handleViewDetails = (location: Location) => {
    setSelectedLocation(location);
    setLocationDialogMode("view");
    setLocationDialogOpen(true);
  };

  // Open edit dialog
  const handleEdit = (location: Location) => {
    setSelectedLocation(location);
    setLocationDialogMode("edit");
    setLocationDialogOpen(true);
  };

  // Handle location dialog success
  const handleLocationDialogSuccess = () => {
    // Reload locations list
    const companyLocations = mockLocations.filter(
      (loc) => loc.companyId === (user?.companyId || "comp-1")
    );
    setLocations(companyLocations);
    
    toast.success(
      locationDialogMode === "create"
        ? "Location created successfully!"
        : "Location updated successfully!"
    );
  };

  // Handle LocationAdmin dialog success
  const handleLocationAdminSuccess = () => {
    // LocationAdmin was created, refresh available admins if needed
    toast.success("Location admin created successfully!");
  };

  // Toggle location active status
  const handleToggleActive = async (location: Location) => {
    try {
      await locationService.updateLocation({
        id: location.id,
        isActive: !location.isActive,
      });
      
      // Update local state
      setLocations(locations.map(loc => 
        loc.id === location.id ? { ...loc, isActive: !loc.isActive } : loc
      ));
      
      toast.dismiss();
      toast.success(`Location ${!location.isActive ? 'activated' : 'deactivated'}`);
    } catch (error) {
      toast.dismiss();
      toast.error("Could not update location status");
      console.error(error);
    }
  };

  // Prepare defaultValues for location dialog
  const getLocationDialogDefaultValues = () => {
    if (!selectedLocation || locationDialogMode === "create") return undefined;
    
    return {
      id: selectedLocation.id,
      name: selectedLocation.name,
      address: selectedLocation.address,
      city: selectedLocation.city,
      postalCode: selectedLocation.postalCode,
      locationAdmins: selectedLocation.locationAdmins || [],
    };
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-3xl font-bold mb-2">Locations</h1>
          <p className="text-muted-foreground">
            Manage arcade locations for your company
          </p>
        </div>
        {isCompanyAdmin && (
          <Button onClick={handleOpenCreate}>
            <Plus className="mr-2 h-4 w-4" />
            Add Location
          </Button>
        )}
      </div>

      <div className="rounded-lg border bg-card">
        {isLoading ? (
          <div className="p-6 text-center">
            <p className="text-sm text-muted-foreground">Loading locations...</p>
          </div>
        ) : locations.length === 0 ? (
          <div className="p-6">
            <p className="text-sm text-muted-foreground">
              No locations yet. Add your first location.
            </p>
          </div>
        ) : (
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Name</TableHead>
                <TableHead>City</TableHead>
                <TableHead>Country</TableHead>
                <TableHead>Address</TableHead>
                <TableHead>Admins</TableHead>
                <TableHead>Status</TableHead>
                <TableHead className="text-right">Actions</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {locations.map((location) => (
                <TableRow key={location.id}>
                  <TableCell className="font-medium">{location.name}</TableCell>
                  <TableCell>{location.city}</TableCell>
                  <TableCell>{location.country}</TableCell>
                  <TableCell>
                    {location.address}, {location.postalCode}
                  </TableCell>
                  <TableCell>
                    {location.locationAdmins && location.locationAdmins.length > 0
                      ? location.locationAdmins.join(", ")
                      : "No admins assigned"}
                  </TableCell>
                  <TableCell>
                    <span className={`text-xs px-2 py-0.5 rounded ${location.isActive ? 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200' : 'bg-gray-100 text-gray-800 dark:bg-gray-800 dark:text-gray-200'}`}>
                      {location.isActive ? "Active" : "Inactive"}
                    </span>
                  </TableCell>
                  <TableCell className="text-right">
                    <div className="flex items-center justify-end gap-2">
                      <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => handleToggleActive(location)}
                        className="p-2"
                        aria-label={location.isActive ? "Deactivate location" : "Activate location"}
                      >
                        <Power 
                          className={`h-5 w-5 transition-colors ${
                            location.isActive 
                              ? "text-green-600 hover:text-green-700 dark:text-green-500" 
                              : "text-red-600 hover:text-red-700 dark:text-red-500"
                          }`}
                        />
                      </Button>
                      <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => handleEdit(location)}
                      >
                        Edit
                      </Button>
                      <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => handleViewDetails(location)}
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

      {/* Unified Location Dialog */}
      <LocationDialog
        open={locationDialogOpen}
        onOpenChange={setLocationDialogOpen}
        mode={locationDialogMode}
        companyId={user?.companyId || "comp-1"}
        availableAdmins={availableAdmins}
        defaultValues={getLocationDialogDefaultValues()}
        onSuccess={handleLocationDialogSuccess}
      />

      {/* LocationAdmin Dialog (from Zustand store) */}
      <LocationAdminDialog
        open={isLocationAdminDialogOpen}
        onOpenChange={(isOpen) => {
          if (!isOpen) closeLocationAdminDialog();
        }}
        mode="create"
        companyId={user?.companyId || "comp-1"}
        locations={locations}
        onSuccess={handleLocationAdminSuccess}
      />
    </div>
  );
}
