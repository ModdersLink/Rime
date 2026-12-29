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
	/// BlendMaskChooserControllerAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IBlendMaskChooserControllerAsset :
		IBlendMaskControllerAsset
	{
		/// <remarks>
		/// Entries: 'ChooserEntryAsset[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IChooserEntryAsset?> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PolicyRef: 'ChooserPolicyAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IChooserPolicyAsset? PolicyRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentChoice: 'AntAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAntAsset? CurrentChoice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendCurveType: 'SeqCurveType' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 2 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		SeqCurveType BlendCurveType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendDuration: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float BlendDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChooseOnReset: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool ChooseOnReset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChooseEveryUpdate: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool ChooseEveryUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreezeChoiceOnBlendOut: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool FreezeChoiceOnBlendOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
