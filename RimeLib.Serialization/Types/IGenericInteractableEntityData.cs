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
	/// GenericInteractableEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IGenericInteractableEntityData :
		IGameComponentEntityData
	{
		/// <remarks>
		/// TargetableComponentData: 'METargetableComponentData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMETargetableComponentData? TargetableComponentData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractableComponentData: 'InteractableComponentData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IInteractableComponentData? InteractableComponentData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
