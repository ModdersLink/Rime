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
	/// CryoGroupCompositeLayer, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICryoGroupCompositeLayer :
		ICryoBaseCompositeLayer
	{
		/// <remarks>
		/// Layers: 'CryoBaseCompositeLayer[]' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ICryoBaseCompositeLayer?> Layers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupName: 'CString' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25.<br/>
		/// </remarks>
		string GroupName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTextureClear: 'Boolean' in FC25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in Madden26.<br/>
		/// Default: false in FC25.<br/>
		/// </remarks>
		bool EnableTextureClear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'CryoQuadTransform' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Scale: { x: 1.0, y: 1.0 }, AspectRatio: { x: 1.0, y: 1.0 }, Translation: { x: 0.0, y: 0.0 }, Rotation: 0.0, WrapNegativeYCoords: false, LegacyTranslatorMode: false, WrapPositiveXCoords: false, WrapPositiveYCoords: false, WrapNegativeXCoords: false } in FC26.<br/>
		/// </remarks>
		ICryoQuadTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
