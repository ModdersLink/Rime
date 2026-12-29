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
	/// RegisteredEffectData, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IRegisteredEffectData :
		IDataContainer
	{
		/// <remarks>
		/// NegativeVisualEnvironment: 'VisualEnvironmentBlueprint' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// </remarks>
		IVisualEnvironmentBlueprint? NegativeVisualEnvironment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'CString' in FC25, FC26, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositiveVisualEnvironment: 'VisualEnvironmentBlueprint' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// </remarks>
		IVisualEnvironmentBlueprint? PositiveVisualEnvironment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'Guid' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC25, FC26.<br/>
		/// </remarks>
		Guid Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualEnvironmentPriorty: 'Int32' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int VisualEnvironmentPriorty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOwned: 'Boolean' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool IsOwned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNormalRange: 'Boolean' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in FC25.<br/>
		/// </remarks>
		bool IsNormalRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueStyle: 'EffectValueStyle' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		EffectValueStyle ValueStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCustom: 'Boolean' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool IsCustom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
