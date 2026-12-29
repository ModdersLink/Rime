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
	/// FifaAccessoryVisibilityControlEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaAccessoryVisibilityControlEntityData :
		IEntityData
	{
		/// <remarks>
		/// AccessoryVisibilyGroup: 'AccessoryVisibilityControlDataAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAccessoryVisibilityControlDataAsset? AccessoryVisibilyGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// initData: 'FifaPlayerInitData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFifaPlayerInitData? initData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
