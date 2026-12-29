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
	/// MECSMAction_ModifyShields, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_ModifyShields :
		IMECSMServerAction
	{
		/// <remarks>
		/// Entity: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'ModificationAction' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		ModificationAction Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unit: 'ModificationUnits' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		ModificationUnits Unit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amount: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? Amount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
