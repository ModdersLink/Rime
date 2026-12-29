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
	/// BanterSituationData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IBanterSituationData :
		IDataContainer
	{
		/// <remarks>
		/// Response: 'BanterResponseData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IBanterResponseData? Response
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionGraphExpressionType: 'TypeRef' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// </remarks>
		TypeRef ConditionGraphExpressionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Situations: 'BanterSituationData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IBanterSituationData?> Situations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionGraphExpression: 'BanterConditionGraph' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IBanterConditionGraph? ConditionGraphExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
