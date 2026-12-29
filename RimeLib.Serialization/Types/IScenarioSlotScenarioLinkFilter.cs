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
	/// ScenarioSlotScenarioLinkFilter, declared in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IScenarioSlotScenarioLinkFilter :
		IScenarioSlotRelativeFilter
	{
		/// <remarks>
		/// _field_0x45a05dc1: 'ScenarioLinkTest[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<ScenarioLinkTest> _field_0x45a05dc1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa9f75249: 'ScenarioLinkTest[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<ScenarioLinkTest> _field_0xa9f75249
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoPassFilterWithoutPreviousScenario: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25.<br/>
		/// </remarks>
		bool AutoPassFilterWithoutPreviousScenario
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestsToPass: 'ScenarioLinkTest[]' in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<ScenarioLinkTest> TestsToPass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestsToFail: 'ScenarioLinkTest[]' in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<ScenarioLinkTest> TestsToFail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
