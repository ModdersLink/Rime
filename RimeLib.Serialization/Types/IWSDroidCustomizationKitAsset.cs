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
	/// WSDroidCustomizationKitAsset, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWSDroidCustomizationKitAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Identifier: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		uint Identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gameplay: 'WSDroidCustomizationGameplayAsset' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IWSDroidCustomizationGameplayAsset? Gameplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blueprint: 'DroidCompanionControllableBlueprint' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IDroidCompanionControllableBlueprint? Blueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
