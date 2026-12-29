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
	/// EATActionGraph, declared in Beyond, Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IEATActionGraph :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of EATActionGraph.Actions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IExpressionAction?&gt;: 'ExpressionAction[]' from Beyond.<br/>
		/// IList&lt;IEATExpressionAction?&gt;: 'EATExpressionAction[]' from Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ActionsUnion(IList<IExpressionAction?>, IList<IEATExpressionAction?>);

		/// <remarks>
		/// Actions: 'ExpressionAction[]' in Beyond, 'EATExpressionAction[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ActionsUnion Actions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
