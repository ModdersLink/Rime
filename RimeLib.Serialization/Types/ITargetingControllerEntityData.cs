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
	/// TargetingControllerEntityData, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ITargetingControllerEntityData :
		IEntityData
	{
		/// <remarks>
		/// Targets: 'QueryEntityResult' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Walrus, Blittable in Whiteshark.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Walrus, { PointerCastToInt: 0 } in Whiteshark.<br/>
		/// </remarks>
		IQueryEntityResult Targets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOnCreation: 'Boolean' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: true in Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableOnCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 1 in Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
