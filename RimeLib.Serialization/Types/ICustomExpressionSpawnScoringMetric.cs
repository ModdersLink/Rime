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
	/// CustomExpressionSpawnScoringMetric, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ICustomExpressionSpawnScoringMetric :
		ISpawnScoringMetricBase
	{
		/// <remarks>
		/// ExpressionParamToPropertyHashMapping: 'ExpressionParamToPropertyHashMapping[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IExpressionParamToPropertyHashMapping> ExpressionParamToPropertyHashMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FunctionType: 'TypeRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		TypeRef FunctionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
