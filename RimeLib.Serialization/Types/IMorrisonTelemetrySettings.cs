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
	/// MorrisonTelemetrySettings, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IMorrisonTelemetrySettings :
		ISystemSettings
	{
		/// <remarks>
		/// XpBucketCategories: 'TagStringPair[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ITagStringPair> XpBucketCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurvivalScoreFunctions: 'ExpressionFunctionTypeInfoAsset[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IExpressionFunctionTypeInfoAsset?> SurvivalScoreFunctions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImportantDecisions: 'ImportantDecisionPersistence[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IImportantDecisionPersistence> ImportantDecisions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XpBucketNames: 'TagStringPair[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ITagStringPair> XpBucketNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerTickDelay: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 5.0 in Morrison.<br/>
		/// </remarks>
		float PlayerTickDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
