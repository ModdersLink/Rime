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
	/// ScenarioStatusBoolAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IScenarioStatusBoolAsset :
		IValueAsset
	{
		/// <summary>
		/// The type of ScenarioStatusBoolAsset.MatchModeTrue, which differs between games.
		/// </summary>
		/// <remarks>
		/// ScenarioStatusMatchMode: 'ScenarioStatusMatchMode' from Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Void: 'Void' from FC26.<br/>
		/// </remarks>
		public union MatchModeTrueUnion(ScenarioStatusMatchMode, Void);

		/// <summary>
		/// The type of ScenarioStatusBoolAsset.MatchModeFalse, which differs between games.
		/// </summary>
		/// <remarks>
		/// ScenarioStatusMatchMode: 'ScenarioStatusMatchMode' from Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Void: 'Void' from FC26.<br/>
		/// </remarks>
		public union MatchModeFalseUnion(ScenarioStatusMatchMode, Void);

		/// <remarks>
		/// _field_0x01b993db: 'Int32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		int _field_0x01b993db
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xaf2f78c2: 'Int32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		int _field_0xaf2f78c2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7e3cd25e: 'ScenarioStatusMatchMode' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		ScenarioStatusMatchMode _field_0x7e3cd25e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x500105ad: 'ScenarioStatusMatchMode' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		ScenarioStatusMatchMode _field_0x500105ad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatusFlagsTrue: 'Int32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		int StatusFlagsTrue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatusFlagsFalse: 'Int32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		int StatusFlagsFalse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchModeTrue: 'ScenarioStatusMatchMode' in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison, 'Void' in FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison, none in FC26.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC25, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		MatchModeTrueUnion MatchModeTrue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchModeFalse: 'ScenarioStatusMatchMode' in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison, 'Void' in FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison, none in FC26.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC25, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		MatchModeFalseUnion MatchModeFalse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
