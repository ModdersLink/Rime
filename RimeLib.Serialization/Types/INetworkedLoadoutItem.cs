///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// NetworkedLoadoutItem, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface INetworkedLoadoutItem
	{
		/// <remarks>
		/// LoadoutSlotId: 'LoadoutSlotId' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Id: 0 } in Glacier.<br/>
		/// </remarks>
		ILoadoutSlotId LoadoutSlotId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PackageId: 'PackageId' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Id: 0 } in Glacier.<br/>
		/// </remarks>
		IPackageId PackageId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
