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
	/// TimelineTrackExpressionCondition, declared in Dingo, Dingo_1.0.32.5, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26.<br/>
	/// </remarks>
	public interface ITimelineTrackExpressionCondition :
		ITimelineTrackDataConditionsBase
	{
		/// <remarks>
		/// FunctionAssetRef: 'FunctionTypeInfoRef' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IFunctionTypeInfoRef FunctionAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputParameters: 'TimelineKeyBoxedValuePair[]' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IList<ITimelineKeyBoxedValuePair> InputParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledValue: 'TimelineKeyBoxedValuePair[]' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IList<ITimelineKeyBoxedValuePair> EnabledValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EcsEntityLookupKey: 'Guid' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		Guid EcsEntityLookupKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
