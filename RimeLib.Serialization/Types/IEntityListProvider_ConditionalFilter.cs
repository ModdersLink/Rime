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
	/// EntityListProvider_ConditionalFilter, declared in Beyond, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IEntityListProvider_ConditionalFilter :
		IEntityListProvider
	{
		/// <remarks>
		/// EntityList: 'EntityListProvider' in Beyond, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IEntityListProvider? EntityList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Condition: 'BoolProvider' in Beyond, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnFirst: 'Boolean' in Beyond, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool ReturnFirst
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCount: 'IntegerProvider' in Glacier, Morrison.<br/>
		/// Flags: none in Glacier, Morrison.<br/>
		/// </remarks>
		IIntegerProvider? MaxCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopOnFirstFail: 'Boolean' in Glacier, Morrison.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Glacier, Morrison.<br/>
		/// </remarks>
		bool StopOnFirstFail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
