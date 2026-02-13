import { useAuth } from "@/context/AuthContext";
import { UserRole } from "@/types/auth";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";

export default function HomePage() {
  const { user, login } = useAuth();

  const handleRoleChange = (newRole: UserRole) => {
    if (!user) return;
    
    // Update user with new role ><(((°>
    const updatedUser = {
      ...user,
      role: newRole,
    };
    
    login(updatedUser, "mock-jwt-token");
  };

  return (
    <>
      <h1 className="text-4xl font-bold mb-2">Home</h1>
      <p className="text-muted-foreground mb-4">
        This is where the main information should go
      </p>
      
      {/* Role Selector for Testing */}
      <div className="mt-6 p-4 rounded-lg border bg-blue-50 dark:bg-blue-950">
        <Label htmlFor="role-selector" className="text-sm font-medium mb-2 block">
          Test Different Roles
        </Label>
        <Select value={user?.role} onValueChange={(value) => handleRoleChange(value as UserRole)}>
          <SelectTrigger id="role-selector" className="w-full max-w-xs">
            <SelectValue placeholder="Select a role" />
          </SelectTrigger>
          <SelectContent>
            <SelectItem value={UserRole.NewbringerAdmin}>
              NewbringerAdmin
            </SelectItem>
            <SelectItem value={UserRole.CompanyAdmin}>
              CompanyAdmin
            </SelectItem>
            <SelectItem value={UserRole.LocationAdmin}>
              LocationAdmin
            </SelectItem>
            <SelectItem value={UserRole.LocationOperator}>
              LocationOperator
            </SelectItem>
          </SelectContent>
        </Select>
        <p className="text-xs text-muted-foreground mt-2">
          Switch roles to see different permissions and pages
        </p>
      </div>
      
      <div className="mt-6 p-4 rounded-lg border bg-muted/50">
        <p className="text-sm font-medium mb-2">Current User Info:</p>
        <div className="space-y-1 text-sm">
          <p><span className="font-semibold">Name:</span> {user?.name}</p>
          <p><span className="font-semibold">Email:</span> {user?.email}</p>
          <p><span className="font-semibold text-primary">Role:</span> <span className="font-mono bg-primary/10 px-2 py-0.5 rounded">{user?.role}</span></p>
        </div>
      </div>
    </>
  );
}
